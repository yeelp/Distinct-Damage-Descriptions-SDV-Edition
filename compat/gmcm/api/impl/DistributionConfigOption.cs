using System;
using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class DistributionConfigOption : AbstractStringConfigOption
{
    internal DistributionConfigOption(string name, string tooltip, string desc, Func<string> getVal, Action<string> setVal) : base(name, tooltip, desc, getVal, setVal) {}
    public override bool Validate(string val)
    {
        return ConfigReadingRegex.DIST_REGEX.IsMatch(val);
    }
}