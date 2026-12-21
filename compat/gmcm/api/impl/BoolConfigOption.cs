using System;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class BoolConfigOption : AbstractConfigOption<bool>
{
    internal BoolConfigOption(string name, string tooltip, string? desc, Func<bool> getVal, Action<bool> setVal) : base(name, tooltip, desc, getVal, setVal) {}

    internal BoolConfigOption(string name, string tooltip, Func<bool> getVal, Action<bool> setVal) : this(name, tooltip, null, getVal, setVal) {}

    public override void AddConfigOptionAfterDescription(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        menu.AddBoolOption(
            mod: manifest,
            name: () => Name,
            tooltip: () => Tooltip,
            getValue: () => GetValue(),
            setValue: (value) => SetValue(value)
        );
    }

    public override bool Validate(bool val)
    {
        return true;
    }
}