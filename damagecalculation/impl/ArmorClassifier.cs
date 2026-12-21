using System;
using System.Collections.Generic;
using System.Linq;

using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.DamageCalculation.Impl;

internal sealed class ArmorClassifier : ICalculationClassifier<IDictionary<EquipmentSlot, IArmorResistances>>
{
    public IDictionary<EquipmentSlot, IArmorResistances> Classify(DamageContext ctx)
    {
        IDictionary<EquipmentSlot, IArmorResistances> armors = new Dictionary<EquipmentSlot, IArmorResistances>{
            {EquipmentSlot.SHIRT, Defaults.DEFAULT_ARMOR},
            {EquipmentSlot.PANTS, Defaults.DEFAULT_ARMOR},
            {EquipmentSlot.BOOTS, Defaults.DEFAULT_ARMOR}
        };
        ctx.GetDefender().GetAsFarmer().IfPresent((farmer) =>
        {
            foreach(EquipmentSlot slot in armors.Keys)
            {
                GetItem(farmer, slot).Map((i) => i.QualifiedItemId).IfPresent((i) => armors[slot] = DDDConfigurations.Armors.GetOrFallbackToDefault(i));
            }
        });
        Logger.GetInstance().Debug($"CLASSIFIED ARMOR RESISTANCES: {StringUtils.DictionaryToString(armors, (s) => s.Name(), (a) => a.ToString())}");
        return armors;
    }

    private static Maybe<Item> GetItem(Farmer farmer, EquipmentSlot slot)
    {
        return Maybe<Item>.Nullable(slot switch
        {
            EquipmentSlot.SHIRT => farmer.shirtItem.Get(),
            EquipmentSlot.PANTS => farmer.pantsItem.Get(),
            EquipmentSlot.BOOTS => farmer.boots.Get(),
            _ => throw new ArgumentException($"Invalid Equipment Slot: {slot}")
        });
    }
}