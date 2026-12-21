using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

public class DistributionTooltipAppender<T, D> : AbstractKeyTooltipAppender<T, D> where T : Item where D : IDistribution
{
    private readonly IDDDConfiguration<D> _config;
    public DistributionTooltipAppender(string header, string suffix, IDDDConfiguration<D> config) : base(header, suffix)
    {
        _config = config;
    }

    protected override Maybe<D> GetWeights(T t)
    {
        return _config.GetSafe(t.QualifiedItemId);
    }
}