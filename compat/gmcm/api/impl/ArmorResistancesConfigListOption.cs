using System;
using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class ArmorResistancesConfigListOption : AbstractConfigListOption
{
    internal ArmorResistancesConfigListOption(int index, Func<string> getVal) : base(index, getVal) {}

    public override bool Validate(string val)
    {
        string[] args = val.Split(";");
        return args.Length == 2 && ConfigReadingRegex.DIST_REGEX_ALLOW_EMPTY.IsMatch(val);
    }
}