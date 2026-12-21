using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.API.Impl;

internal sealed class Resistances : IResistances
{
    private readonly IDictionary<IDDDDamageType, float> _resists;
    private readonly ISet<IDDDDamageType> _immunities;

    public Resistances(IDictionary<IDDDDamageType, float> resists, ISet<IDDDDamageType> immunities)
    {
        _resists = resists;
        _immunities = immunities;
    }

    public Resistances(IDictionary<IDDDDamageType, float> resists) : this(resists, new HashSet<IDDDDamageType>()) {}

    public float GetResistance(IDDDDamageType type)
    {
        return _resists.ContainsKey(type) ? _resists[type] : default;
    }

    public bool HasImmunity(IDDDDamageType type)
    {
        return _immunities.Contains(type);
    }

    public void SetImmunity(IDDDDamageType type)
    {
        _immunities.Add(type);
    }

    public void SetResistance(IDDDDamageType type, float amount)
    {
        _resists[type] = amount;
    }

    public override string ToString()
    {
        return $"Resistances: {StringUtils.DictionaryToString(_resists, (t) => $"Type: {t.GetDisplayName()}", (v) => $"{v} {(v < 0 ? "Weakness" : "Resistance")}")}, Immunities: {StringUtils.EnumerableToString(_immunities, (t) => t.GetDisplayName())}";
    }
}