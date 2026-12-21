using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using StardewValley;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;

public sealed class TooltipTransformer
{
    public static void DrawDDDText<T>(SpriteBatch batch, ref int x, ref int y, SpriteFont font, T t) where T : Item
    {
        foreach(IText text in TooltipDistributor.GetTextForTooltip(Game1.input.GetKeyboardState(), t))
        {
            text.DrawText(batch, ref x, ref y, font);
        }
    }

    public static void AlterTooltipTextBox<T>(SpriteFont font, int width, int height, ref Point currDimensions, T t) where T : Item
    {
        IEnumerable<IText> text = TooltipDistributor.GetTextForTooltip(Game1.input.GetKeyboardState(), t);
        if(text.Any())
        {
            currDimensions.X = Math.Max(Math.Max(width, currDimensions.X), text.Max((t) => t.TextWidth(font)) + 48);
            if(currDimensions.Y == 0)
            {
                currDimensions.Y = height;
            }
            currDimensions.Y += text.Sum((t) => t.TextHeight(font) + 4) + 4;
        }
    }
}