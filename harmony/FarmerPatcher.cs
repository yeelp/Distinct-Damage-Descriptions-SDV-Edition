using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

using StardewValley;
using StardewValley.Monsters;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal class FarmerPatcher : DamageFloorRemover
{
    //we don't really need this, but we extend it to grab the damage floor transpiler method to use after the regular transpiler.
    FarmerPatcher() : base(typeof(Farmer), TAKE_DAMAGE, typeof(int), typeof(bool), typeof(Monster)) {}

    protected override string TranspilerMethodName => nameof(TakeDamageTranspiler);
    internal static readonly MethodInfo RUMBLE_TWO_FLOATS = DDDHarmonyUtils.GetMethodInfo(typeof(Rumble), nameof(Rumble.rumble), new System.Type[] {typeof(float), typeof(float)});
    internal static CodeMatch[] DAMAGE_FLOOR_MATCH = new CodeMatch[]
    {
        new(OpCodes.Call, RUMBLE_TWO_FLOATS),
        new(OpCodes.Ldc_I4_1),
        new(OpCodes.Ldarg_1),
        new(OpCodes.Ldloc_S)
    };

    private static readonly ISet<OpCode> OPERAND_CHECKS = new HashSet<OpCode>()
    {
        OpCodes.Call  
    };

    public static void BeforeTakeDamage(ref Monster damager, Farmer __instance, out bool __state)
    {
        __state = __instance.CanBeDamaged();
        if(__state && !CombatCalculations.IsClue(CombatCalculations.ContextClue.PROJECTILE))
        {
            CombatCalculations.AddCalculation(damager, __instance);    
        }
    }

    public static void AfterTakeDamage(bool __state)
    {
        if(__state)
        {
            CombatCalculations.PopCalculation();        
        }
    }

    public static IEnumerable<CodeInstruction> TakeDamageTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        IEnumerable<CodeInstruction> result = DDDTranspilers.FARMER_TAKE_DAMAGE.Inject(instructions);
        return Transpiler(result, DAMAGE_FLOOR_MATCH, OPERAND_CHECKS, 1);
    }

    internal static void SetThorns()
    {
        CombatCalculations.SetContextClue(CombatCalculations.ContextClue.THORNS);
    }
}