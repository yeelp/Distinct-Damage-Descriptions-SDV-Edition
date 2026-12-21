using System.Collections.Generic;
using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

using Microsoft.Xna.Framework.Input;

using StardewValley;
using StardewValley.Objects.Trinkets;
using StardewValley.Tools;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;

public sealed class TooltipDistributor
{
    private static readonly IKeyTooltipTextAppender<Item> _itemAppender = new DistributionTooltipAppender<Item, IDamageDistribution>("Damage Distribution", "Damage", DDDConfigurations.Items);
    private static readonly IKeyTooltipTextAppender<Item> _armorAppender = new DistributionTooltipAppender<Item, IArmorResistances>("Armor Effectiveness", "Effectiveness", DDDConfigurations.Armors);
    private static readonly IKeyTooltipTextAppender<Slingshot> _slingshotAppender = new SlingshotDamageDistributionAppender();
    private static readonly IKeyTooltipTextAppender<Trinket> _trinketAppender = new ProjectileDamageDistributionAppender<Trinket>(DDDConfigurations.TrinketProjectiles);

    public static IEnumerable<IText> GetTextForTooltip(KeyboardState state, Item item)
    {
        //only if there is actually ammo in slingshot should we show projectile distribution.
        if(item is Slingshot slingshot && slingshot.attachments[0] != null)
        {
            return _slingshotAppender.GetText(slingshot, state);
        }
        if(DDDConfigurations.Items.Configured(item.QualifiedItemId))
        {
            return _itemAppender.GetText(item, state);
        }
        if(DDDConfigurations.Armors.Configured(item.QualifiedItemId))
        {
            return _armorAppender.GetText(item, state);
        }
        if(item is Trinket t && DDDConfigurations.TrinketProjectiles.Configured(t.QualifiedItemId))
        {
            return _trinketAppender.GetText(t, state);
        }
        return new List<IText>();
    }
}