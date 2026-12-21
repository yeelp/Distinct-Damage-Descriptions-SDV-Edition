namespace DistinctDamageDescriptionsSDV.Config.Damage;
public sealed class DamageCategory
{
    public enum TrinketDetectionMethod
    {
        SPRITE,
        TRINKET
    }

    public string[] ItemDamage { get; set; } = DefaultValues.WEAPON_DAMAGE;

    public string[] MonsterDamage { get; set; } = DefaultValues.MONSTER_DAMAGE;

    public string[] SlingshotDamage { get; set; } = DefaultValues.SLINGSHOT_PROJECTILES;

    public string[] TrinketDamage { get; set; } = DefaultValues.TRINKET_PROJECTILES;

    public string[] SpriteToTrinketHint { get; set; } = DefaultValues.SPRITE_TO_TRINKET;

    public string[] MonsterProjectileDamage { get; set; } = DefaultValues.MONSTER_PROJECTILES;

    public string PepperRexFireDamage { get; set; } = DefaultValues.PEPPER_REX_FIRE_BREATH_DAMAGE;

    public string SkeletonMageProjectileDamage { get; set; } = DefaultValues.SKELETON_MAGE_PROJECTILE_DAMAGE;

    public bool FallDamageEnabled { get; set; } = true;

    public bool ExplosionDamageEnabled { get; set; } = true;

    public string ExplosionDistribution { get; set; } = DefaultValues.EXPLOSION_DIST;

    public string ThornsRingDistribution { get; set; } = DefaultValues.THORNS_RING_DAMAGE;

    public TrinketDetectionMethod TrinketProjectileDetection { get; set; } = TrinketDetectionMethod.TRINKET;
}