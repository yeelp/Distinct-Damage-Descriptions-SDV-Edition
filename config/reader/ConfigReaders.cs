using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal class DamageDistributionConfigReader : DistributionConfigReader<IDamageDistribution>
{
    public DamageDistributionConfigReader(string name, Func<string[]> configList, IDDDConfiguration<IDamageDistribution> config) : base(name, configList, config, true, (dict) => new DamageDistribution(dict)) {}

    protected override bool ValidateEntry(string s)
    {
        return ConfigReadingRegex.DIST_REGEX.IsMatch(s);
    }

    protected override bool PostValidation(IDictionary<IDDDDamageType, float> dict)
    {
        return Math.Abs(dict.Values.Sum() - 1) <= DamageDistribution.SUM_OF_WEIGHTS_TOLERANCE;
    }
}

internal sealed class ArmorResistancesConfigReader : DistributionConfigReader<IArmorResistances>
{
    public ArmorResistancesConfigReader() : base("Armor Resistances", () => DistinctDamageDescriptions.Config.Resistances.ClothesResistances, DDDConfigurations.Armors, true, (dict) => new ArmorResistances(dict)) {}

    protected override bool PostValidation(IDictionary<IDDDDamageType, float> dict)
    {
        return true;
    }

    protected override bool ValidateEntry(string s)
    {
        return ConfigReadingRegex.DIST_REGEX_ALLOW_EMPTY.IsMatch(s);
    }
}

internal sealed class ResistancesConfigReader : MapParsingConfigReader<IResistances>
{
    public ResistancesConfigReader() : base("Monster Resistances", () => DistinctDamageDescriptions.Config.Resistances.MonsterResistances, DDDConfigurations.MonsterResistances, true) {}

    protected override IResistances ParseEntry(string s, string[] additionalInfo)
    {
        if(!ConfigReadingRegex.RESIST_REGEX.IsMatch(s))
        {
            ConfigReadingUtilities.ThrowFormatException($"{s} is a malformed set of resistances!");
        }
        if(!ConfigReadingRegex.IMMUNITY_REGEX.IsMatch(additionalInfo[0]))
        {
            ConfigReadingUtilities.ThrowFormatException($"{additionalInfo[0]} is a malformed list of immunities!");
        }
        IDictionary<IDDDDamageType, float> dict = ConfigReadingUtilities.ParseMap(this, s, ConfigReadingUtilities.ParseDamageType, float.Parse);
        if(additionalInfo[0].Equals("[]"))
        {
            return new Resistances(dict);
        }
        return new Resistances(dict, additionalInfo[0][1..^1].Split(",", StringSplitOptions.TrimEntries).Select(ConfigReadingUtilities.ParseDamageType).ToHashSet());
    }
}

internal sealed class SingleResistanceConfigReader : DDDSingleStringConfigReader
{
    private static readonly Regex FULL_RESIST_REGEX = new(ConfigReadingRegex.RESIST_REGEX.ToString() + ";" + ConfigReadingRegex.IMMUNITY_REGEX.ToString());
    private readonly string _key;

    public SingleResistanceConfigReader(string name, string key, Func<string> configGetter, Func<string> fallback) : base(name, configGetter, fallback)
    {
        _key = key;
    }

    protected override bool IsEntryValid(string s)
    {
        return FULL_RESIST_REGEX.IsMatch(s);
    }

    protected override void ParseEntry(string s)
    {
        string[] info = s.Split(";");
        IDictionary<IDDDDamageType, float> dict = ConfigReadingUtilities.ParseMap(this, info[0], ConfigReadingUtilities.ParseDamageType, float.Parse);
        DDDConfigurations.MonsterResistances.Put(_key, info[1].Equals("[]") ? new Resistances(dict) : new Resistances(dict, info[1][1..^1].Split(",", StringSplitOptions.TrimEntries).Select(ConfigReadingUtilities.ParseDamageType).ToHashSet()));
    }
}

internal sealed class SingleDamageDistributionConfigReader : DDDSingleStringConfigReader
{
    private readonly Action<IDamageDistribution> _action;
    public SingleDamageDistributionConfigReader(string name, Func<string> configGetter, Func<string> fallback, Action<IDamageDistribution> action) : base(name, configGetter, fallback)
    {
        _action = action;
    }

    protected override bool IsEntryValid(string s)
    {
        return ConfigReadingRegex.DIST_REGEX.IsMatch(s);
    }

    protected override void ParseEntry(string s)
    {
        IDictionary<IDDDDamageType, float> dict = ConfigReadingUtilities.ParseMap(this, s, ConfigReadingUtilities.ParseDamageType, float.Parse);
        if(Math.Abs(dict.Values.Sum() - 1) <= DamageDistribution.SUM_OF_WEIGHTS_TOLERANCE)
        {
            _action(new DamageDistribution(dict));
        }
        else
        {
            ConfigReadingUtilities.ThrowFormatException($"DDD's {GetName()} has weights that do not add to 1! Check config!");
        }
    }
}