using DistinctDamageDescriptionsSDV.Lib;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class CorePage : AbstractConfigPage
{
    readonly IConfigOption<bool> SuppressWarnings = new BoolConfigOption(
        "Suppress Warnings", 
        "Supresses DDD's warning outputs. Only enable if you're okay with no warnings!", 
        () => DistinctDamageDescriptions.Config.SuppressWarnings, 
        (val) => DistinctDamageDescriptions.Config.SuppressWarnings = val
    );

    readonly IConfigOption<bool> DebugMode = new BoolConfigOption(
        "Debug Mode",
        "Turn on debug mode, which will cause DDD to send debug messages into SMAPI's logs. This will likely cause log spam.",
        "If you need to debug things with DDD or need to submit a bug report with SMAPI's log, make sure you have DebugMode enabled.",
        () => DistinctDamageDescriptions.Config.DebugMode,
        (val) => DistinctDamageDescriptions.Config.DebugMode = val
    );
    readonly IConfigOption<bool> DebugHarmony = new BoolConfigOption(
        "Debug Harmony",
        "Turning this on will enable Harmony's debug mode to write all Harmony patches to a text file harmony.log.txt on your Desktop.",
        () => DistinctDamageDescriptions.Config.DebugHarmony,
        (val) => DistinctDamageDescriptions.Config.DebugHarmony = val
    );
    readonly IConfigOption<string> DamageFloorRule = new EnumConfigOption<DamageFloorRule>(
        "Damage Floor Rule",
        "Change how DDD handles minimum damage. See the valid options above for descriptions",
        new string[] {
            "A description of the DamageFloorRule options below:",
            "MIN_0_BOTH: Damage can be reduced to a minimum of 0 for farmers and monsters.",
            "MIN_0_BOTH_IMMUNITY_ONLY: Same as MIN_0_BOTH, but can only reduce the damage when a damage type the defender is immune to is used.",
            "MIN_0_MONSTERS: Damage can be reduced to a minimum of 0 for monsters only.",
            "MIN_0_MONSTERS_IMMUNITY_ONLY: Same as MIN_0_MONSTERS, but can only reduce the damage when a damage type the monster is immune to is used.",
            "MIN_0_PLAYERS: Damage can be reduced to a minimum of 0 for players only.",
            "MIN_0_PLAYERS_ONLY: Same as MIN_0_PLAYERS_ONLY, but can only reduce the damage when a damage type the player is immune to is used.",
            "VANILLA: The default Stardew Valley behaviour; damage can only be reduced to a minimum of 1 (excluding situations where the damage is nullified, like for hiding Rock Crabs)."
        },
        () => DistinctDamageDescriptions.Config.DamageFloorRule,
        (val) => DistinctDamageDescriptions.Config.DamageFloorRule = val
    );

    readonly IConfigPage Damage = new DamageConfigPage();
    readonly IConfigPage Compat = new CompatConfigPage();
    readonly IConfigPage Resist = new ResistConfigPage();
    public CorePage() : base("Core") {}

    public override string GetPageID()
    {
        return "";
    }

    public override void AddPage(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        AddConfigOptions(manifest, menu);
    }

    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        SuppressWarnings.AddConfigOption(manifest, menu);
        DebugMode.AddConfigOption(manifest, menu);
        DebugHarmony.AddConfigOption(manifest, menu);
        AddSubPage(manifest, Damage, menu);
        AddSubPage(manifest, Resist, menu);
        AddSubPage(manifest, Compat, menu);
        DamageFloorRule.AddConfigOption(manifest, menu);
    }
}