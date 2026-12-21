using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class ResistConfigPage : AbstractConfigPage
{
    readonly IConfigOption<string> CursedDollResistances = new ResistancesConfigOption(
        "Cursed Doll Resistances",
        "Set the resistances for Cursed Dolls",
        "Cursed Dolls count as Bats, so this field below is for setting their resistances individually.",
        () => DistinctDamageDescriptions.Config.Resistances.CursedDollResistances,
        (val) => DistinctDamageDescriptions.Config.Resistances.CursedDollResistances = val);
    
    readonly IConfigOption<string> SkeletonMageResistances = new ResistancesConfigOption(
        "Skeleton Mage Resistances",
        "Set the resistance for Skeleton Mages",
        "Skeleton Mages count as Skeletons, so this field below is for setting their resistances individually.",
        () => DistinctDamageDescriptions.Config.Resistances.SkeletonMageResistances,
        (val) => DistinctDamageDescriptions.Config.Resistances.SkeletonMageResistances = val
    );

    readonly IConfigPage MonsterResistances = new ResistancesConfigListPage(
        "Monster Resistances",
        "Set the resistances for monsters",
        new string[]
        {
            "Set the resistances for monsters.",
            "Each entry is of the form id;[(t, a)];[immunities] where:",
            "- id is the internal id of the monster (e.g. Green Slime)",
            "- [(t, a)] is a list of tuples (t, a), separated by commas, that list the resistances this monster has.",
            "- t is the type of damage this monster resists. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage of this type this monster resists. If negative, it will be a weakness; the monster will take more damage. A value of 0.5 means the monster takes 50% less damage from this type, and a value of -0.5 means the monster takes 50% more damage from this type.",
            "- [immunities] is a list of damage types, following the same rules as above, of types that this monster is immune to; they will take no damage from that type.",
            "Monsters not listed here will have no resistances or immunities.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Resistances.MonsterResistances,
        (val) => DistinctDamageDescriptions.Config.Resistances.MonsterResistances = val
    );

    readonly IConfigPage ClothesResistances = new ArmorResistancesConfigListPage(
        "Clothes Resistances",
        "Set the armor effectiveness for clothes",
        new string[]
        {
            "Set the armor effectiveness for each clothing item (shirts, hats, boots).",
            "The combined armor effectiveness of all worn clothing determine how effective the farmer's total defense is against certain types.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is the qualified item id of the clothing (e.g. (B)504).",
            "- [(t, a)] is a list of tuples (t, a), separated by commas, that list the armor effectiveness of this clothing item.",
            "- t is the type of damage this clothing is effective against. Can use 's', 'p', 'b' for slashing, piercing or bludgeoning.",
            "- a is the percentage (as a decimal) of how effective this clothing item is. Even if the clothing item provides no defense on its own, its effectiveness is still used with all other worn clothing effectivess. If a is negative, this will reduce defense against a type, but never less than zero",
            "Clothing not listed here will have no effectiveness.",
            "Malformed entries in this list will be removed."
        },
        () => DistinctDamageDescriptions.Config.Resistances.ClothesResistances,
        (val) => DistinctDamageDescriptions.Config.Resistances.ClothesResistances = val
    );

    internal ResistConfigPage() : base("Resists", "Options relating to resistances") {}
    
    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        AddSubPage(manifest, MonsterResistances, menu);
        AddSubPage(manifest, ClothesResistances, menu);
        CursedDollResistances.AddConfigOption(manifest, menu);
        SkeletonMageResistances.AddConfigOption(manifest, menu);
    }
}