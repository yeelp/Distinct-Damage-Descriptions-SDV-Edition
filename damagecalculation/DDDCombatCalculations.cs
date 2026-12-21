using System;
using System.Collections.Generic;
using System.Linq;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.DamageCalculation.Impl;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.DamageCalculation;

internal sealed class CombatCalculations
{
    internal static readonly ICalculationClassifier<IDamageDistribution> DAMAGE_CLASSIFIER = new DamageClassifier();
    private static readonly ICalculationClassifier<IResistances> RESISTANCES_CLASSIFIER = new ResistancesClassifier();
    private static readonly ICalculationClassifier<IDictionary<EquipmentSlot, IArmorResistances>> ARMOR_CLASSIFIER = new ArmorClassifier();
    private static readonly IContextClassifier CONTEXT_CLASSIFIER = new ContextClassifier();

    public enum ContextClue
    {
        NONE,
        FALL,
        BOMB,
        FIRE,
        THORNS,
        PROJECTILE
    }

    public class Calculation
    {
        private enum State
        {
            DAMAGE_CLASSIFIED,
            ARMOR_CLASSIFIED
        }

        internal enum Result
        {
            IMMUNITY,
            RESISTANCE,
            WEAKNESS
        }

        public DamageContext Context;

        public IDamageDistribution IncomingDist = DamageTypes.UNKNOWN.GetBaseDistribution();

        public bool WasDamageClassified
        {
            get
            {
                return _state[(int) State.DAMAGE_CLASSIFIED];
            }
            set
            {
                _state[(int) State.DAMAGE_CLASSIFIED] = value;
            }
        }

        public bool WasArmorClassified
        {
            get
            {
                return _state[(int) State.ARMOR_CLASSIFIED];
            }
            set
            {
                _state[(int) State.ARMOR_CLASSIFIED] = value;
            }
        }

        private readonly bool[] _state = new bool[Enum.GetValues<State>().Length];

        internal readonly ISet<Result> Results = new HashSet<Result>();

        public int Defense = 0;

        public Calculation(DamageContext ctx)
        {
            Context = ctx;
        }

        public override string ToString()
        {
            return $"Damage Calculation for {Context.GetDefender()}: Attacker: {Context.GetAttacker().Map((p) => p.ToString()).OrElse("NONE")}, Current Defense: {Defense}";
        }
    }

    private static readonly Stack<Calculation> COMBATS = new();
    private static readonly Stack<ContextClue> STORED_CLUES = new();

    public static void SetContextClue(ContextClue clue)
    {
        STORED_CLUES.Push(clue);
    }

    public static bool IsClue(ContextClue clue)
    {
        return GetCurrentClue() == clue;
    }

    private static ContextClue GetCurrentClue()
    {
        STORED_CLUES.TryPeek(out ContextClue current);
        return current;
    }

    public static void AddCalculation(Character? attacker, Character defender)
    {
        AddCalculation(CONTEXT_CLASSIFIER.Classify(attacker, defender));
    }

    public static void AddCalculation(Projectile projectile, Character defender)
    {
        AddCalculation(CONTEXT_CLASSIFIER.Classify(projectile, defender));
    }

    private static void AddCalculation(DamageContext context)
    {
        COMBATS.Push(new(context));
        if(COMBATS.Count > STORED_CLUES.Count)
        {
            STORED_CLUES.Push(ContextClue.NONE);
        }
        Logger.GetInstance().Debug(COMBATS.Peek().ToString());
        Logger.GetInstance().Debug(GetCurrentClue().ToString());
    }

    public static void PopCalculation()
    {
        Calculation calc = COMBATS.Pop();
        STORED_CLUES.Pop();
        Logger.GetInstance().Debug($"Finishing calculation for: {calc.Context.GetDefender()}");
    }

    public static void SetDefense(int amount)
    {
        Calculation calc = COMBATS.Peek();
        calc.Defense = amount;
        Logger.GetInstance().Debug($"Setting base defense for {calc.Context.GetDefender()} to {amount}.");
    }

    public static int ComputeNewDefense()
    {
        Calculation calc = COMBATS.Peek();
        Logger.GetInstance().Debug(GetCurrentClue().ToString());
        ClassifyDamageIfNeeded(calc);
        float sum = 0;
        foreach(IDictionary<IDDDDamageType, float> armorMap in ARMOR_CLASSIFIER.Classify(calc.Context).Values.Select((a) => a.DistributeArmor(calc.Defense)))
        {
            Logger.GetInstance().Debug($"Operating on armor map: {StringUtils.DictionaryToString(armorMap, (t) => t.GetDisplayName(), (a) => a.ToString())}");
            foreach(IDDDDamageType type in calc.IncomingDist.GetCategories())
            {
                if(armorMap.ContainsKey(type))
                {
                    sum += armorMap[type];
                }
            }
        }
        calc.WasArmorClassified = true;
        Logger.GetInstance().Debug($"Final defense: {sum}");
        return (int) sum;
    }

    public static int CalculateNewDamage(int damage)
    {
        Calculation calc = COMBATS.Peek();
        Logger.GetInstance().Debug($"Initial damage to {(calc.WasArmorClassified ? "Farmer after defense" : "monster")}: {damage}");
        ClassifyDamageIfNeeded(calc);
        IDictionary<IDDDDamageType, float> dmgMap = calc.IncomingDist.DistributeDamage(damage);
        IResistances resists = RESISTANCES_CLASSIFIER.Classify(calc.Context);
        if(resists != Defaults.DEFAULT_RESISTANCES)
        {    
            foreach(IDDDDamageType type in dmgMap.Keys)
            {
                if(dmgMap[type] <= 0.0f || resists.HasImmunity(type))
                {
                    calc.Results.Add(Calculation.Result.IMMUNITY);
                    dmgMap[type] = 0.0f;
                    continue;
                }
                float resistance = resists.GetResistance(type);
                dmgMap[type] = dmgMap[type] * (1 - resistance);
                if(resistance != 0)
                {
                    calc.Results.Add(resistance < 0 ? Calculation.Result.WEAKNESS : Calculation.Result.RESISTANCE);
                }
            }
        }
        float sum = dmgMap.Values.Sum();
        Logger.GetInstance().Debug($"Final damage: {sum}");
        DDDEffects.PerformEffects(calc, damage, sum);
        return DistinctDamageDescriptions.Config.DamageFloorRule.BoundDamage(calc.Context, calc.Results, (int) sum);
    }

    private static void ClassifyDamageIfNeeded(Calculation calc)
    {
        if(calc.WasDamageClassified)
        {
            return;
        }
        calc.IncomingDist = DAMAGE_CLASSIFIER.Classify(calc.Context);
        calc.WasDamageClassified = true;
    }

    public static int ComputeFarmerDefense(Farmer farmer)
    {
        return farmer.buffs.Defense + (farmer.stats.Get("Book_Defense") != 0 ? 1 : 0);
    }
}