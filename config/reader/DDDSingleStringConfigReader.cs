using System;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal abstract class DDDSingleStringConfigReader : IDDDConfigReader
{
    private readonly string _name;
    private readonly Func<string> _config, _fallback;

    public DDDSingleStringConfigReader(string name, Func<string> configGetter, Func<string> backup)
    {
        _name = name;
        _config = configGetter;
        _fallback = backup;
    }

    public string GetName()
    {
        return _name;
    }

    public void Read()
    {
        string entry = _config();
        if(IsEntryValid(entry))
        {
            ParseEntry(entry);
        }
        else
        {
            ParseEntry(_fallback());
        }
    }

    public bool ShouldTime()
    {
        return false;
    }

    protected abstract bool IsEntryValid(string s);

    protected abstract void ParseEntry(string s);
}