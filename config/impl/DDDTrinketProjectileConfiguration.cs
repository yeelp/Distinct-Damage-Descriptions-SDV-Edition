using System.Linq;

using DistinctDamageDescriptionsSDV.API.Impl;
using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.Config.Impl;

internal sealed class DDDTrinketProjectileConfiguration : DDDProjectileConfiguration<string>
{
    internal static readonly IDDDConfiguration<string> SPRITE_HINTS = new DDDBaseConfiguration<string>(() => "");

    public DDDTrinketProjectileConfiguration() : base(() => DamageTypes.FORCE.GetBaseDistribution(), (s) => s) {}

    public static Maybe<string> ConvertToKey(Projectile p, GameLocation location)
    {
        if(DistinctDamageDescriptions.Config.Damage.TrinketProjectileDetection == Damage.DamageCategory.TrinketDetectionMethod.SPRITE)
        {
            return SPRITE_HINTS.GetSafe(p.currentTileSheetIndex.Value.ToString());
        }
        if(p.theOneWhoFiredMe?.Get(location) is not Farmer f)
        {
            return Maybe<string>.Empty();
        }
        return Maybe<string>.Nullable(f.trinketItems.Select((t) => t.QualifiedItemId).First(DDDConfigurations.TrinketProjectiles.Configured));
    }

}