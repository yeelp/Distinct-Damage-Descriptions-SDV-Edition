using System.Collections.Generic;

namespace DistinctDamageDescriptionsSDV.API.Impl;

public sealed class Defaults 
{
    public static readonly IResistances DEFAULT_RESISTANCES = new Resistances(new Dictionary<IDDDDamageType, float>());

    public static readonly IArmorResistances DEFAULT_ARMOR = new ArmorResistances(new Dictionary<IDDDDamageType, float>());
}