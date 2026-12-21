using DistinctDamageDescriptionsSDV.TooltipSystem;

using Microsoft.Xna.Framework.Graphics;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.Harmony;

internal class TooltipInfoPatcher<T> where T : Item
{
    public static void AddTooltipInfo(ref SpriteBatch spriteBatch, ref int x, ref int y, ref SpriteFont font, T __instance)
    {
        TooltipTransformer.DrawDDDText(spriteBatch, ref x, ref y, font, __instance);
    }
}