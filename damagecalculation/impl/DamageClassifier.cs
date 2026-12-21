using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Config.Impl;
using DistinctDamageDescriptionsSDV.Lib;
using DistinctDamageDescriptionsSDV.Registries;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.DamageCalculation.Impl;

internal sealed class DamageClassifier : ICalculationClassifier<IDamageDistribution>
{
    public IDamageDistribution Classify(DamageContext ctx)
    {
        IDamageDistribution dist = DDDRegistries.Distributions.GetDamageDistribution(ctx).OrElseGet(() => ctx.GetProjectile().Map((p) =>
        {
            if(p.GetShooter().IsFarmer())
            {
                Projectile projectile = p.GetProjectile();
                IDDDProjectileConfiguration<string> config = DDDConfigurations.SlingshotProjectiles;
                return Maybe<string>.Nullable(projectile.itemId?.Get())
                    .Map((id) => GetProjectileDistribution(id, DDDConfigurations.SlingshotProjectiles))
                .OrElseGet(() => DDDTrinketProjectileConfiguration.ConvertToKey(projectile, Game1.currentLocation)
                    .Map((k) => GetProjectileDistribution(k, DDDConfigurations.TrinketProjectiles))
                .Get());
            }
            return p.GetShooter().GetAsMonster().Map((m) => GetProjectileDistribution(m, DDDConfigurations.MonsterProjectiles)).Get();
        }).OrElseGet(() => ctx.GetAttacker()
            .Map((attacker) => attacker.GetAsFarmer()
                .Map((farmer) => DDDConfigurations.Items.GetOrFallbackToDefault(farmer.ActiveItem.QualifiedItemId))
            .OrElseGet(() => attacker.GetAsMonster()
                .Map((m) => DDDConfigurations.MonsterDamage.GetOrFallbackToDefault(m.Name))
            .Get()))
        .OrElse(DamageTypes.UNKNOWN.GetBaseDistribution())));
        Logger.GetInstance().Debug($"CLASSIFIED DAMAGE DISTRIBUTION: {dist}");
        return dist;
    }

    private static IDamageDistribution GetProjectileDistribution<K>(K key, IDDDProjectileConfiguration<K> config)
    {
        return config.GetFromKeySafe(key).OrElseGet(() => config.DefaultValue);
    }
}