namespace DistinctDamageDescriptionsSDV.API.Impl;

public sealed class DamageTypes
{
    public static readonly IDDDDamageType UNKNOWN = new DDDDamageType("unknown", 0xff000000, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType BLUDGEONING = new DDDDamageType("bludgeoning");
    public static readonly IDDDDamageType PIERCING = new DDDDamageType("piercing");
    public static readonly IDDDDamageType SLASHING = new DDDDamageType("slashing");
    public static readonly IDDDDamageType ACID = new DDDDamageType("acid", 0xff00e600, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType COLD = new DDDDamageType("cold", 0xffd8db00, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType FIRE = new DDDDamageType("fire", 0xff005fdb, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType FORCE = new DDDDamageType("force", 0xff0021db, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType LIGHTNING = new DDDDamageType("lightning", 0xffcf0000, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType NECROTIC = new DDDDamageType("necrotic", 0xff404040, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType POISON = new DDDDamageType("poison", 0xffba0076, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType PSYCHIC = new DDDDamageType("psychic", 0xff8400ff, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType RADIANT = new DDDDamageType("radiant", 0xff5efaff, IDDDDamageType.Designation.Special);
    public static readonly IDDDDamageType THUNDER = new DDDDamageType("thunder", 0xffc9c9c9, IDDDDamageType.Designation.Special);
}