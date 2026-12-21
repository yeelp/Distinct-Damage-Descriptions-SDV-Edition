using System;

using DistinctDamageDescriptionsSDV.API;

namespace DistinctDamageDescriptionsSDV.Config.Impl;

public class DDDProjectileConfiguration<Key> : DDDBaseConfiguration<IDamageDistribution>, IDDDProjectileConfiguration<Key>
{

    private readonly Func<Key, string> _converter;

    public DDDProjectileConfiguration(Func<IDamageDistribution> defaultVal, Func<Key, string> converter) : base(defaultVal: defaultVal)
    {
        _converter = converter;
    }

    public string ConvertKey(Key k)
    {
        return _converter(k);
    }
}