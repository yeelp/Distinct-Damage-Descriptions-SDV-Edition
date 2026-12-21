using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API;

internal interface IConfigOption<T>
{
    internal string Name { get; }
    internal string Tooltip { get; }
    internal string? Description { get; }
    internal int OptionId { get; }
    T GetValue();
    void SetValue(T val);
    void AddConfigOption(IManifest manifest, IGenericModConfigMenuApi menu);
    bool Validate(T val);
}