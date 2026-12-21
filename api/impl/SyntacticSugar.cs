using System;
using System.Collections.Generic;

namespace DistinctDamageDescriptionsSDV.API.Impl;
internal sealed class DamageDistribution : Distribution, IDamageDistribution
{
    public const float SUM_OF_WEIGHTS_TOLERANCE = 0.01f;
    public DamageDistribution(IDictionary<IDDDDamageType, float> dist) : base(dist)
    {
        float sum = 0;
        foreach(float f in dist.Values)
        {
            sum += f;
        }
        if(Math.Abs(sum - 1) > SUM_OF_WEIGHTS_TOLERANCE)
        {
            throw new ArgumentException($"Distribution {dist} has weights that don't add up to 1!");
        }
    }
}

internal sealed class ArmorResistances : Distribution, IArmorResistances
{
    public ArmorResistances(IDictionary<IDDDDamageType, float> dist) : base(dist) {}
}