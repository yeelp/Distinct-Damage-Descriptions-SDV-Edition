using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley.Tools;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

public sealed class SlingshotDamageDistributionAppender : ProjectileDamageDistributionAppender<Slingshot>
{
    public SlingshotDamageDistributionAppender() : base(DDDConfigurations.SlingshotProjectiles) {}
    protected override Maybe<IDamageDistribution> GetWeights(Slingshot t)
    {
        //We expect ammo to exist.
        return Maybe<IDamageDistribution>.Is(DDDConfigurations.SlingshotProjectiles.GetOrFallbackToDefault(t.attachments[0].QualifiedItemId));
    }
}