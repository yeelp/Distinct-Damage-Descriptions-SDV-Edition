using System;
using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal abstract class DistributionConfigReader<T> : MapParsingConfigReader<T> where T : IDistribution
{
    private readonly Func<IDictionary<IDDDDamageType, float>, T> _factory;

    public DistributionConfigReader(string name, Func<string[]> configList, IDDDConfiguration<T> config, bool shouldTime, Func<IDictionary<IDDDDamageType, float>, T> factory) : base(name, configList, config, shouldTime)
    {
        _factory = factory;
    }

    protected override T ParseEntry(string s, string[] additionalInfo)
    {
        if(!ValidateEntry(s))
        {
            ConfigReadingUtilities.ThrowFormatException($"{s} is not a valid entry for {GetName()}!");
        }
        IDictionary<IDDDDamageType, float> dict = ConfigReadingUtilities.ParseMap(this, s, ConfigReadingUtilities.ParseDamageType, float.Parse);
        if(!PostValidation(dict))
        {
            ConfigReadingUtilities.ThrowArgumentException($"The resulting parsed config entry {StringUtils.DictionaryToString(dict, (t) => t.GetName(), (v) => v.ToString())} is invalid for {GetName()}!");
        }
        return _factory(dict);
    }

    protected abstract bool ValidateEntry(string s);

    protected abstract bool PostValidation(IDictionary<IDDDDamageType, float> dict);
}