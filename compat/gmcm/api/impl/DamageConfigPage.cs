using DistinctDamageDescriptionsSDV.Config.Damage;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal sealed class DamageConfigPage : AbstractConfigPage
{
    readonly IConfigPage SpriteToTrinketHint = new SimpleConfigListPage(
        "Sprite To Trinket Hint",
        "Set the sprite index to trinket association.",
        new string[] { 
            "If you are using Trinket Projectile Detection as SPRITE, you need to set the links between projectile sprites and the Trinket.",
            "Each entry gets its own textbox and is in the form id;item where:",
            "- id is the tilesheet sprite index, which should be a number. You'll need to look at the actual game/mod files to find this.",
            "- item is the qualified item id of the trinket that shoots this projectile.",
            "Invalid entries will be added to the config, but will not be used."
        },
        () => DistinctDamageDescriptions.Config.Damage.SpriteToTrinketHint,
        (val) => DistinctDamageDescriptions.Config.Damage.SpriteToTrinketHint = val
    );

    readonly IConfigPage ItemDamage = new DamageDistributionConfigListPage(
        "Item Damage",
        "Set damage distributions for weapons.",
        new string[]
        {
            "Set the item damage distributions for anything in the game.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is qualified item id of the weapon/tool (e.g. (W)61 or (T)GoldAxe).",
            "- [(t, a)] is a list of tuples (t, a) separated by commas, that list the percent of each damage type the tool or weapon does.",
            "- t is the type of damage. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage inflicted by this weapon that will count as this type. If a is 0, it is ignored.",
            "ALL percents MUST add to 1!",
            "Items not specified will do bludgeoning damage.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Damage.ItemDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.ItemDamage = val
    );

    readonly IConfigPage MonsterDamage = new DamageDistributionConfigListPage(
        "Monster Damage",
        "Set damage distributions for monsters",
        new string[]
        {
            "Set the damage distributions monsters use when attacking the farmer.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is internal id of the monster (e.g. Green Slime).",
            "- [(t, a)] is a list of tuples (t, a) separated by commas, that list the percent of each damage type the monster does.",
            "- t is the type of damage. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage inflicted by this monster that will count as this type. If a is 0, it is ignored.",
            "ALL percents MUST add to 1!",
            "Monsters not specified will do bludgeoning damage.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Damage.MonsterDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.MonsterDamage = val
    );

    readonly IConfigPage TrinketDamage = new DamageDistributionConfigListPage(
        "Trinket Damage",
        "Set damage distributions for projectiles fired from trinkets.",
        new string[]
        {
            "Set the damage distributions used for projectiles fired via trinkets.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is the qualified item id of the trinket (e.g. (TR)MagicQuiver).",
            "- [(t, a)] is a list of tuples (t, a) separated by commas, that list the percent of each damage type the trinket projectile does.",
            "- t is the type of damage. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage inflicted by this trinket that will count as this type. If a is 0, it is ignored.",
            "ALL percents MUST add to 1!",
            "Trinkets not specified will do force damage.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Damage.TrinketDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.TrinketDamage = val
    );

    readonly IConfigPage MonsterProjectileDamage = new DamageDistributionConfigListPage(
        "Monster Projectile Damage",
        "Set the damage distributions used by monster projectiles.",
        new string[]
        {
            "Set the damage distributions used for projectiles fired by monsters.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is the internal id of the monster (e.g. Green Slime))",
            "- [(t, a)] is a list of tuples (t, a) separated by commas, that list the percent of each damage type the projectile does.",
            "- t is the type of damage. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage inflicted by this projectile that will count as this type. If a is 0, it is ignored.",
            "ALL percents MUST add to 1!",
            "Monsters not specified will do piercing damage with their projectiles.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Damage.MonsterProjectileDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.MonsterProjectileDamage = val
    );

    readonly IConfigPage SlingshotDamage = new DamageDistributionConfigListPage(
        "Slingshot Projectile Damage",
        "Set the damage distribution of slingshot projectiles",
        new string[]
        {
            "Set the damage distribution used for projectiles fired from the slingshot.",
            "Each entry is of the form id;[(t, a)] where:",
            "- id is the qualified item id of the projectile launched from the slingshot (e.g. (O)386, which is Iridium Ore)",
            "- [(t, a)] is a list of tuples (t, a), separated by commas that list the percent of each damage type the projectile does.",
            "- t is the type of damage. Can use 's', 'p', 'b' instead for slashing, piercing or bludgeoning.",
            "- a is the percent of damage inflicted by this projectile that will count as this type. If a is 0, it is ignored.",
            "ALL percents MUST add to 1!",
            "Projectile not specified will do bludgeoning damage.",
            "Malformed or invalid entries that don't follow these rules will be removed."
        },
        () => DistinctDamageDescriptions.Config.Damage.SlingshotDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.SlingshotDamage = val
    );

    readonly IConfigOption<string> PepperRexFireDamage = new DistributionConfigOption(
        "Pepper Rex Fire Breath Distribution",
        "Set the distribution used for Pepper Rex's fire breath.",
        "Pepper Rexes breathe fire, which can count as a separate distribution specified below. This is different from their on contact damage distribution, which is set in Monster Damage.",
        () => DistinctDamageDescriptions.Config.Damage.PepperRexFireDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.PepperRexFireDamage = val
    );

    readonly IConfigOption<string> SkeletonMageProjectileDamage = new DistributionConfigOption(
        "Skeleton Mage Projectile Distribution",
        "Set the distribution used for the ice projectile shot by skeleton mages.",
        "Skeleton Mages and Skeletons have the same internal names, but they both shoot different projectiles. This following option is for setting the projectile distribution used for Skeleton Mages.",
        () => DistinctDamageDescriptions.Config.Damage.SkeletonMageProjectileDamage,
        (val) => DistinctDamageDescriptions.Config.Damage.SkeletonMageProjectileDamage = val
    );

    readonly IConfigOption<bool> FallDamageEnabled = new BoolConfigOption(
        "Enable Falling Distribution",
        "If set, falling down mineshafts in Skull Cavern will count as bludgeoning damage and will get reduced by bludgeoning-effective clothes. If unset, it will behave like vanilla.",
        () => DistinctDamageDescriptions.Config.Damage.FallDamageEnabled,
        (val) => DistinctDamageDescriptions.Config.Damage.FallDamageEnabled = val
    );

    readonly IConfigOption<bool> ExplosionDamageEnabled = new BoolConfigOption(
        "Enable Explosion Distribution",
        "If set, explosions will use the Explosion Distribution. Otherwise, they will ignore armor effectiveness and resistances.",
        () => DistinctDamageDescriptions.Config.Damage.ExplosionDamageEnabled,
        (val) => DistinctDamageDescriptions.Config.Damage.ExplosionDamageEnabled = val
    );

    readonly IConfigOption<string> ExplosionDistribution = new DistributionConfigOption(
        "Explosion Distribution",
        "Set the distributions used by explosions.",
        "If Enable Explosion Distribution is true, the following option is the distribution used for explosions.",
        () => DistinctDamageDescriptions.Config.Damage.ExplosionDistribution,
        (val) => DistinctDamageDescriptions.Config.Damage.ExplosionDistribution = val
    );

    readonly IConfigOption<string> ThornsRingDistribution = new DistributionConfigOption(
        "Thorns Ring Distribution",
        "Set the distirbution used by the Thorns Ring.",
        "The Thorns Ring deals damage back to monsters that attack the player. This following option sets the distirbution used.",
        () => DistinctDamageDescriptions.Config.Damage.ThornsRingDistribution,
        (val) => DistinctDamageDescriptions.Config.Damage.ThornsRingDistribution = val
    );

    readonly IConfigOption<string> TrinketProjectileDetection = new EnumConfigOption<DamageCategory.TrinketDetectionMethod>(
        "Trinket Detection Method",
        "Set the method DDD uses for detecting projectile shot by equipped trinkets.",
        new string[]
        {
            "DDD needs to know what trinket fired what projectile for determining the distribution for that projectile. There are two ways it can do this:",
            "SPRITE: DDD will attempt to use the sprite sheet index to figure out what trinket fired the projectile. You need to link the sprite sheet index to the id of the trinket in Sprite To Trinket Hints.",
            "TRINKET: DDD will use the first configured trinket the player is wearing and use that to determine the distribution.",
            "For vanilla, the option you select below doesn't matter, because only one trinket fires projectiles that do damage (Magic Quiver), so both options will give the same result. But for modded trinkets, you may wish to set things up differently."
        },
        () => DistinctDamageDescriptions.Config.Damage.TrinketProjectileDetection,
        (val) => DistinctDamageDescriptions.Config.Damage.TrinketProjectileDetection = val
    );

    internal DamageConfigPage() : base("Damage", "Options relating to damage distributions.") {}

    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        AddSubPage(manifest, ItemDamage, menu);
        AddSubPage(manifest, MonsterDamage, menu);
        AddSubPage(manifest, SlingshotDamage, menu);
        AddSubPage(manifest, TrinketDamage, menu);
        AddSubPage(manifest, MonsterProjectileDamage, menu);
        PepperRexFireDamage.AddConfigOption(manifest, menu);
        SkeletonMageProjectileDamage.AddConfigOption(manifest, menu);
        FallDamageEnabled.AddConfigOption(manifest, menu);
        ExplosionDamageEnabled.AddConfigOption(manifest, menu);
        ExplosionDistribution.AddConfigOption(manifest, menu);
        ThornsRingDistribution.AddConfigOption(manifest, menu);
        TrinketProjectileDetection.AddConfigOption(manifest, menu);
        AddSubPage(manifest, SpriteToTrinketHint, menu);
    }
}