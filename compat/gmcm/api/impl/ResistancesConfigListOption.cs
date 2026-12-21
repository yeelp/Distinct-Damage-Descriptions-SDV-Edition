using System;
using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class ResistancesConfigListOption : AbstractConfigListOption
{
    internal ResistancesConfigListOption(int index, Func<string> getVal) : base(index, getVal) {}

    public override bool Validate(string val)
    {
        string[] args = val.Split(";");
        return args.Length == 3 && ConfigReadingRegex.RESIST_REGEX.IsMatch(args[1]) && ConfigReadingRegex.IMMUNITY_REGEX.IsMatch(args[2]);
    }
}