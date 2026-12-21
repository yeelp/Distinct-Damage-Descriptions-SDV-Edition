namespace DistinctDamageDescriptionsSDV.Harmony;

using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

using StardewValley;
using StardewValley.Monsters;

public static class GameLocationPatcher
{
    public static IEnumerable<CodeInstruction> PerformDamagePlayersTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return DDDTranspilers.PERFORM_DAMAGE_PLAYERS.Inject(instructions);
    }

    public static void SetBombFlag(bool flag)
    {
        if(flag)
        {
            CombatCalculations.SetContextClue(CombatCalculations.ContextClue.BOMB);
        }
    }

    public static IEnumerable<CodeInstruction> DamageMonsterTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return DDDTranspilers.LOCATION_DAMAGE_MONSTER.Inject(instructions);
    }

    public static void AfterDamageMonster()
    {
        
    }

    public static void AddMonsterCalculation(Character attacker, Monster monster, bool isBomb)
    {  
        if(!CombatCalculations.IsClue(CombatCalculations.ContextClue.PROJECTILE))
        {
            SetBombFlag(isBomb);
            CombatCalculations.AddCalculation(attacker, monster);            
        }
    }
}