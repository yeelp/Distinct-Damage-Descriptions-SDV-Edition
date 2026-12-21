using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Config;
using StardewValley;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

public class ProjectileDamageDistributionAppender<T> : DistributionTooltipAppender<T, IDamageDistribution> where T : Item
{
    public ProjectileDamageDistributionAppender(IDDDProjectileConfiguration<string> config) : base("Projectile Distribution", "Damage", config) {}
}