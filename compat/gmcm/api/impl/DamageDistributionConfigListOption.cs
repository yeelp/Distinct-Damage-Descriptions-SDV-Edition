using System;

using DistinctDamageDescriptionsSDV.Config.Reader;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class DamageDistributionConfigListOption : AbstractConfigListOption
{
    internal DamageDistributionConfigListOption(int index, Func<string> getVal) : base(index, getVal) {}

    public override bool Validate(string val)
    {
        string[] args = val.Split(";");
        return args.Length == 2 && ConfigReadingRegex.DIST_REGEX.IsMatch(args[1]);
    }
}