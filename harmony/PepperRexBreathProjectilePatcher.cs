using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

namespace DistinctDamageDescriptionsSDV.Harmony;

public static class PepperRexBreathProjectilePatcher
{
    public static IEnumerable<CodeInstruction> UpdateTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return DDDTranspilers.REX_FIRE_UPDATE.Inject(instructions);
    }

    internal static void SetFire()
    {
        CombatCalculations.SetContextClue(CombatCalculations.ContextClue.FIRE);
    }
}