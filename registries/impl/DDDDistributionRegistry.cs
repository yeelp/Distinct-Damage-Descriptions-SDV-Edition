using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Registries.Impl;

internal sealed class DDDDistributionRegistry : DDDBaseRegistry<IPredefinedDistribution>, IDDDDistributionRegistry
{
    public DDDDistributionRegistry() : base((dist) => dist.GetName(), "Distributions") {}

    public override void Init()
    {
        ((IDDDRegistry<IPredefinedDistribution>) this).RegisterAll(new FallDistribution(), new ExplosionDistribution(), new PepperRexFireDistribution(), new ThornsRingDistribution());
    }

    protected override string GetRegistrationInfo(string regName, IPredefinedDistribution regObject)
    {
        return regName;
    }

    public override void Register(bool suppressOutput, IPredefinedDistribution dist)
    {
        base.Register(suppressOutput, dist);
        if(!DDDConfigLoader.HasReadConfig)
        {
            Logger.GetInstance().Debug($"Enqueuing Config Reader for Distribution {dist.GetName()}");
            dist.GetConfigReaderInstance().IfPresent(DDDConfigLoader.GetInstance().Enqueue);
        }
    }
}