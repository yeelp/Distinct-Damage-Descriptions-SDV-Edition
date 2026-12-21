using System;

using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class ResistancesConfigOption : AbstractStringConfigOption
{
    internal ResistancesConfigOption(string name, string tooltip, string desc, Func<string> getVal, Action<string> setVal) : base(name, tooltip, desc, getVal, setVal) {}
    public override bool Validate(string val)
    {
        return ConfigReadingRegex.RESIST_REGEX.IsMatch(val);
    }
}