using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.Harmony;

public static class MineShaftPatcher
{
    public static void BeforeEnterMineShaft()
    {
        CombatCalculations.SetContextClue(CombatCalculations.ContextClue.FALL);
        CombatCalculations.AddCalculation((Character?) null, Game1.player);
    }

    public static void AfterEnterMineShaft()
    {
        CombatCalculations.PopCalculation();
    }

    public static IEnumerable<CodeInstruction> EnterMineShaftTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return DDDTranspilers.ENTER_MINE_SHAFT.Inject(instructions);
    }

    public static int HandleFallDamage(int damage)
    {
        int defense = CombatCalculations.ComputeFarmerDefense(Game1.player);
        CombatCalculations.SetDefense(defense);
        defense = CombatCalculations.ComputeNewDefense();
        return Math.Max(0, CombatCalculations.CalculateNewDamage(damage - defense));
    }
}