using System;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class ArmorResistancesConfigListPage : AbstractConfigListPage
{
    internal ArmorResistancesConfigListPage(string title, string? tooltip, string[] detailedDescription, Func<string[]> getVal, Action<string[]> setVal) : base(title, tooltip, detailedDescription, getVal, setVal) {}

    internal override AbstractConfigListOption CreateConfigListOption(string v, int index)
    {
        return new ArmorResistancesConfigListOption(index, () => v);
    }
}