using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.DamageCalculation;

using HarmonyLib;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.Harmony;

public static class ProjectilePatcher
{
    public static void AddProjectileCalculation(Projectile projectile, Character defender)
    {
        //debuffing projectiles don't inflict damage - no calculation needed
        if(projectile is not DebuffingProjectile && (defender.IsMonster || defender is Farmer))
        {
            CombatCalculations.SetContextClue(CombatCalculations.ContextClue.PROJECTILE);
            CombatCalculations.AddCalculation(projectile, defender);
        }
    }

    public static IEnumerable<CodeInstruction> OnProjectileCollisionTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return DDDTranspilers.PROJECTILE_ON_COLLISION.Inject(instructions);
    }
}