using System;
using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class EnumConfigOption<T> : AbstractConfigOption<string> where T : struct, Enum
{
    private readonly string[] _textOptions;
    internal EnumConfigOption(string name, string tooltip, string[] desc, Func<T> getVal, Action<T> setVal) : base(name, tooltip, desc, () => Enum.GetName(getVal()) ?? throw new ArgumentException("invalid enum for config getter"), (val) => setVal(Enum.Parse<T>(val)))
    {
        _textOptions = Enum.GetNames<T>();
    }

    public override void AddConfigOptionAfterDescription(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        menu.AddTextOption(
            mod: manifest,
            name: () => Name,
            tooltip: () => Tooltip,
            getValue: () => GetValue(),
            setValue: (value) => SetValue(value),
            allowedValues: _textOptions
        );
    }

    public override bool Validate(string val)
    {
        return Enum.TryParse<T>(val, false, out _);
    }
}