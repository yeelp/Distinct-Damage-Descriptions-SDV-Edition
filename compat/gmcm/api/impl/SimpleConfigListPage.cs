using System;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class SimpleConfigListPage : AbstractConfigListPage
{
    public SimpleConfigListPage(string title, string? desc, string[] detailedDescription, Func<string[]> getVal, Action<string[]> setVal) : base(title, desc, detailedDescription, getVal, setVal) {}

    internal override AbstractConfigListOption CreateConfigListOption(string v, int index)
    {
        return new SimpleConfigListOption(index, 600, AbstractConfigListOption.HEIGHT, () => v);
    }
}