namespace DistinctDamageDescriptionsSDV.Config.Resists;
public sealed class ResistCategory
{
    public string[] MonsterResistances { get; set; } = DefaultValues.MONSTER_RESISTANCES;

    public string[] ClothesResistances { get; set; } = DefaultValues.CLOTHES_RESISTANCES;

    public string CursedDollResistances { get; set; } = DefaultValues.CURSED_DOLL_RESISTANCES;

    public string SkeletonMageResistances { get; set; } = DefaultValues.SKELETON_MAGE_RESISTANCES;
    
}