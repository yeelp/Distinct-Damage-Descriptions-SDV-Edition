using System;

using DistinctDamageDescriptionsSDV.Config.Impl;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal sealed class TrinketProjectileDamageConfigReader : DamageDistributionConfigReader
{
    internal sealed class SpriteHintConfigReader : MultiEntryConfigReader<string>
    {
        internal SpriteHintConfigReader() : base("Trinket Projectile Sprite Hints", () => DistinctDamageDescriptions.Config.Damage.SpriteToTrinketHint, DDDTrinketProjectileConfiguration.SPRITE_HINTS) {}
        protected override Tuple<string, string> ReadEntry(string s)
        {
            string[] entry = s.Split(";");
            return new(entry[0], entry[1]);
        }
    }
    
    internal static IDDDConfigReader SPRITE_HINT_READER = new SpriteHintConfigReader();

    public TrinketProjectileDamageConfigReader() : base("Trinket Projectile Damage", () => DistinctDamageDescriptions.Config.Damage.TrinketDamage, DDDConfigurations.TrinketProjectiles) {}

    public override void Read()
    {
        base.Read();
        SPRITE_HINT_READER.Read();
    }
}