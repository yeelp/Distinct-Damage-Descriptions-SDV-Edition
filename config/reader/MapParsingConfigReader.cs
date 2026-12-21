using System;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal abstract class MapParsingConfigReader<T> : MultiEntryConfigReader<T>
{

    protected MapParsingConfigReader(string name, Func<string[]> configList, IDDDConfiguration<T> config, bool shouldTime) : base(name, configList, config, shouldTime) {}

    protected override Tuple<string, T> ReadEntry(string s)
    {
        string[] args = s.Split(';', StringSplitOptions.TrimEntries);
        if(args.Length < 2)
        {
            ConfigReadingUtilities.ThrowFormatException($"{s} is malformed!");
        }
        return new(args[0], ParseEntry(args[1], args[2..]));
    }

    protected abstract T ParseEntry(string s, string[] additionalInfo);
}