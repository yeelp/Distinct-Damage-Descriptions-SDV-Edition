using System;
using System.Collections;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.API.Impl;
internal class Distribution : IDistribution
{
    private readonly IDictionary<IDDDDamageType, float> _dist;

    public Distribution(IDictionary<IDDDDamageType, float> dist)
    {
        foreach(float f in dist.Values)
        {
            if(f < 0)
            {
                throw new ArgumentException($"Distribution {dist} contains a negative weight which isn't supported.");
            }
        }
        _dist = dist;
    }

    public IDictionary<IDDDDamageType, float> Distribute(int damage)
    {
        IDictionary<IDDDDamageType, float> dist = new Dictionary<IDDDDamageType, float>();
        foreach(KeyValuePair<IDDDDamageType, float> weight in _dist)
        {
            dist[weight.Key] = damage * weight.Value;
        }
        return dist;
    }

    public ISet<IDDDDamageType> GetCategories()
    {
        return new HashSet<IDDDDamageType>(_dist.Keys);
    }

    public IEnumerator<KeyValuePair<IDDDDamageType, float>> GetEnumerator()
    {
        return _dist.GetEnumerator();
    }

    public float GetWeight(IDDDDamageType type)
    {
        return _dist.ContainsKey(type) ? _dist[type] : default;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public override string ToString()
    {
        return StringUtils.DictionaryToString(_dist, (t) => $"Type: {t.GetDisplayName()}", (v) => $"Amount: {v}");
    }
}