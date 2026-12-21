using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;

namespace DistinctDamageDescriptionsSDV.Registries.Impl;

internal sealed class DDDDamageTypeRegistry : DDDBaseRegistry<IDDDDamageType>, IDDDDamageTypeRegistry
{
    public DDDDamageTypeRegistry() : base((type) => type.GetName(), "Damage Type") {}

    public override void Init()
    {
        ((IDDDRegistry<IDDDDamageType>) this).RegisterAll(DamageTypes.ACID, DamageTypes.BLUDGEONING, DamageTypes.COLD, DamageTypes.FIRE, DamageTypes.FORCE, DamageTypes.LIGHTNING, DamageTypes.NECROTIC, DamageTypes.PIERCING, DamageTypes.POISON, DamageTypes.PSYCHIC, DamageTypes.RADIANT, DamageTypes.SLASHING, DamageTypes.THUNDER, DamageTypes.UNKNOWN);
    }

    protected override string GetRegistrationInfo(string regName, IDDDDamageType regObject)
    {
        return $"{regName}, ({regObject.GetDisplayName()})";
    }
}