using System;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal abstract class AbstractStringConfigOption : AbstractConfigOption<string>
{
    internal AbstractStringConfigOption(string name, string tooltip, string desc, Func<string> getVal, Action<string> setVal) : base(name, tooltip, desc, getVal, setVal) {}

    public override void AddConfigOptionAfterDescription(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        menu.AddTextOption(
            mod: manifest,
            name: () => Name,
            tooltip: () => Tooltip,
            getValue: () => GetValue(),
            setValue: (value) => SetValue(value)
        );
    }
}