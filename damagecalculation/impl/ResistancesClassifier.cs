using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley.Monsters;

namespace DistinctDamageDescriptionsSDV.DamageCalculation.Impl;

internal sealed class ResistancesClassifier : ICalculationClassifier<IResistances>
{
    public IResistances Classify(DamageContext ctx)
    {
        IResistances resists = ctx.GetDefender().GetAsMonster().Map((monster) => DDDConfigurations.MonsterResistances.GetOrFallbackToDefault(RetrieveMonsterName(monster))).OrElseGet(() => Defaults.DEFAULT_RESISTANCES);
        Logger.GetInstance().Debug($"CLASSIFIED RESISTANCES: {resists}");
        return resists;
    }

    private static string RetrieveMonsterName(Monster m)
    {
        if(m is Skeleton s && s.isMage.Value)
        {
            return ModConsts.SKELETON_MAGE_KEY;
        }
        else if(m is Bat b && b.cursedDoll.Value && b.Name.Equals("Iridium Bat"))
        {
            return ModConsts.CURSED_DOLL_KEY;
        }
        return m.Name;
    }
}