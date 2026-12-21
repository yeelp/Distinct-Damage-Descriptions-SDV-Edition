using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class DaLionHeartConfigPage : AbstractConfigPage
{
    readonly IConfigOption<bool> EnableBurnDistribution = new BoolConfigOption(
        "Enable Burn Distribution",
        "When enabled, taking damage from the Burnt effect counts as the distribution specified in Burn Distribution.",
        "DaLionHeart changes the Burnt effect to do damage over time instead of debuffing player stats. You can enable this option here.",
        () => DistinctDamageDescriptions.Config.Compat.DaLionHeart.EnableBurnDistribution,
        (val) => DistinctDamageDescriptions.Config.Compat.DaLionHeart.EnableBurnDistribution = val
    );
    readonly IConfigOption<string> BurnDistribution = new DistributionConfigOption(
        "Burn Distribution",
        "Set the distribution used for the Burnt effect. See the Damage section's description for how to input the distribution here.",
        "This is the distribution used when taking damage from the Burnt effect.",
        () => DistinctDamageDescriptions.Config.Compat.DaLionHeart.BurnDistribution,
        (val) => DistinctDamageDescriptions.Config.Compat.DaLionHeart.BurnDistribution = val
    );
    internal DaLionHeartConfigPage() : base("DaLionHeart", "Alter compat with DaLionHeart core mod.") {}

    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        EnableBurnDistribution.AddConfigOption(manifest, menu);
        BurnDistribution.AddConfigOption(manifest, menu);
    }
}