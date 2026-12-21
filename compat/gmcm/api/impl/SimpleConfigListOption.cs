using System;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal class SimpleConfigListOption : AbstractConfigListOption
{
    internal SimpleConfigListOption(int index, int width, int height, Func<string> getVal) : base(index, width, height, getVal) {}

    public override bool Validate(string val)
    {
        return !val.Trim().Equals("");
    }
}