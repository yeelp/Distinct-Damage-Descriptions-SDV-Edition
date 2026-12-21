using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal abstract class MultiEntryConfigReader<T> : IDDDConfigReader
{
    private readonly string _name;
    private readonly IDDDConfiguration<T> _config;
    private readonly Func<string[]> _configListGetter;

    private readonly bool _shouldTime;

    protected MultiEntryConfigReader(string name, Func<string[]> configListGetter, IDDDConfiguration<T> config, bool shouldTime)
    {
        _name = name;
        _configListGetter = configListGetter;
        _config = config;
        _shouldTime = shouldTime;
    }

    protected MultiEntryConfigReader(string name, Func<string[]> configListGetter, IDDDConfiguration<T> config) : this(name, configListGetter, config, false) {}

    public string GetName()
    {
        return _name;
    }

    public virtual void Read()
    {
        Stopwatch? stopwatch = null;
        string suffix = "";
        if(ShouldTime())
        {
            stopwatch = Stopwatch.StartNew();
        }
        foreach (string s in _configListGetter())
        {
            Logger.GetInstance().Debug(s);
            if(ConfigReadingRegex.IsComment(s))
            {
                continue;
            }
            Tuple<string, T> t = ReadEntry(s);
            _config.Put(t.Item1, t.Item2);
        }
        if(ShouldTime())
        {
            //won't be null here
            stopwatch!.Stop();
            suffix = $" in {FormatTimeElapsed(stopwatch.Elapsed)}.";
        }
        Logger.GetInstance().Info($"Finished reading {GetName()}{suffix}");
    }

    public bool ShouldTime()
    {
        return _shouldTime;
    }

    protected abstract Tuple<string, T> ReadEntry(string s);

    private static string FormatTimeElapsed(TimeSpan ts)
    {
        KeyValuePair<string, double> kvp = new Dictionary<string, double>()
        {
            {"m", ts.TotalMinutes},
            {"s", ts.TotalSeconds},
            {"ms", ts.TotalMilliseconds},
            {"us", ts.TotalMilliseconds * 1000}
        }.First((kvp) => kvp.Value >= 1);
        return $"{kvp.Value:F2} {kvp.Key}";
    }
}