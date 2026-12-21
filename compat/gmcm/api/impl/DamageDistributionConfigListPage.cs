using System;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class DamageDistributionConfigListPage : AbstractConfigListPage
{
    internal DamageDistributionConfigListPage(string title, string? desc, string[] detailedDescription, Func<string[]> getVal, Action<string[]> setVal) : base(title, desc, detailedDescription, getVal, setVal) {}

    internal override AbstractConfigListOption CreateConfigListOption(string v, int index)
    {
        return new DamageDistributionConfigListOption(index, 600, AbstractConfigListOption.HEIGHT, () => v);
    }
}