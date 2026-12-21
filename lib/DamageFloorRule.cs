using System;
using System.Collections.Generic;
using DistinctDamageDescriptionsSDV.DamageCalculation;
using StardewValley;

namespace DistinctDamageDescriptionsSDV.Lib;
public enum DamageFloorRule
{
    MIN_0_BOTH,
    MIN_0_BOTH_IMMUNITY_ONLY,
    MIN_0_MONSTERS,
    MIN_0_MONSTERS_IMMUNITY_ONLY,
    MIN_0_PLAYERS,
    MIN_0_PLAYERS_IMMUNITY_ONLY,
    VANILLA
}

public static class DamageFloorRuleExtensions
{
    internal static int BoundDamage(this DamageFloorRule rule, DamageContext ctx, ISet<CombatCalculations.Calculation.Result> results, int damage)
    {
        return rule switch
        {
            DamageFloorRule.MIN_0_BOTH => Math.Max(0, damage),
            DamageFloorRule.MIN_0_BOTH_IMMUNITY_ONLY => BoundDamageImmunityOnly(DamageFloorRule.MIN_0_BOTH, ctx, results, damage),
            DamageFloorRule.MIN_0_MONSTERS => BoundDamage(ctx, results, (p) => p.GetAsMonster(), damage),
            DamageFloorRule.MIN_0_MONSTERS_IMMUNITY_ONLY => BoundDamageImmunityOnly(DamageFloorRule.MIN_0_MONSTERS, ctx, results, damage),
            DamageFloorRule.MIN_0_PLAYERS => BoundDamage(ctx, results, (p) => p.GetAsFarmer(), damage),
            DamageFloorRule.MIN_0_PLAYERS_IMMUNITY_ONLY => BoundDamageImmunityOnly(DamageFloorRule.MIN_0_PLAYERS, ctx, results, damage),
            _ => Math.Max(1, damage)
        };
    }

    private static int BoundDamage<T>(DamageContext ctx, ISet<CombatCalculations.Calculation.Result> results, Func<DamageContext.Participant, Maybe<T>> f, int damage) where T : Character
    {
        return f(ctx.GetDefender()).Map((c) => DamageFloorRule.MIN_0_BOTH).OrElse(DamageFloorRule.VANILLA).BoundDamage(ctx, results, damage);
    }

    private static int BoundDamageImmunityOnly(DamageFloorRule ruleToCall, DamageContext ctx, ISet<CombatCalculations.Calculation.Result> results, int damage)
    {
        return (results.Contains(CombatCalculations.Calculation.Result.IMMUNITY) ? ruleToCall : DamageFloorRule.VANILLA).BoundDamage(ctx, results, damage);
    }
}