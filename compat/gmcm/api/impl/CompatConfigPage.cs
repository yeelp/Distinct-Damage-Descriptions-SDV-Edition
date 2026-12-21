using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class CompatConfigPage : AbstractConfigPage
{
    readonly IConfigPage DaLionHeart = new DaLionHeartConfigPage();

    internal CompatConfigPage() : base("Compat", "Change DDD compat with other supported mods.") {}

    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        AddSubPage(manifest, DaLionHeart, menu);
    }
}