using Microsoft.Xna.Framework.Graphics;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;

/// <summary>
/// Root of the text heirarchy.
/// </summary>
public interface IText
{
    /// <summary>
    /// Draw the text on screen. The x parameter will be altered by the expected space the text occupies in the specified font.
    /// </summary>
    /// <param name="batch">The current sprite batch</param>
    /// <param name="x">x position</param>
    /// <param name="y">y position</param>
    /// <param name="font">font drawn in</param>
    void DrawText(SpriteBatch batch, ref int x, ref int y, SpriteFont font);

    /// <summary>
    /// Get the text's width in the suppiled font.
    /// </summary>
    /// <param name="font">font to get width in.</param>
    /// <returns></returns>
    int TextWidth(SpriteFont font);

    /// <summary>
    /// Get the text's height in the supplied font.
    /// </summary>
    /// <param name="font">font to get height in.</param>
    /// <returns></returns>
    int TextHeight(SpriteFont font);
}