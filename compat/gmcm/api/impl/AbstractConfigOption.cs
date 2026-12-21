using System;
using System.Linq;
using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal abstract class AbstractConfigOption<T> : IConfigOption<T>
{
    private static int _idDispatcher = 0;
    private readonly string _name, _tooltip;
    private readonly int _id;
    private readonly string? _desc;

    private readonly Func<T> _getter;

    private readonly Action<T> _setter;

    internal AbstractConfigOption(string name, string tooltip, string? desc, Func<T> getVal, Action<T> setVal)
    {
        _name = name;
        _tooltip = tooltip;
        _id = _idDispatcher++;
        _desc = desc;
        _getter = getVal;
        _setter = setVal;
    }

    internal AbstractConfigOption(string name, string tooltip, string[] desc, Func<T> getVal, Action<T> setVal) : this(name, tooltip, desc.Aggregate((s1, s2) => s1 + Environment.NewLine + s2), getVal, setVal) {}

    public string Name => _name;

    public string Tooltip => _tooltip;

    public string? Description => _desc;

    public int OptionId => _id;

    public T GetValue()
    {
        return _getter();
    }

    public void SetValue(T val)
    {
        if(Validate(val))
        {
            _setter(val);
            return;
        }
        Logger.GetInstance().Err($"Could not validate input {val}, leaving unchanged.");
    }

    public void AddConfigOption(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        if(Description is not null) {
            menu.AddParagraph(manifest, () => Description);
        }
        AddConfigOptionAfterDescription(manifest, menu);
    }

    public abstract void AddConfigOptionAfterDescription(IManifest manifest, IGenericModConfigMenuApi menu);
    public abstract bool Validate(T val);
}