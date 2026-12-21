

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;
internal abstract class AbstractText : IText
{
    protected readonly string _text;
    private readonly Color? _color, _bgcolor;

    protected AbstractText(string text, Color color, Color bg) : this(text)
    {
        _color = color;
        _bgcolor = bg;
    }

    protected AbstractText(string text)
    {
        _text = text;
    }

    public virtual void DrawText(SpriteBatch batch, ref int x, ref int y, SpriteFont font)
    {
        Vector2 pos = new(x + 16, y + 16 + 4);
        for(float i = 0.0f; i <= 2.0f; i += 2.0f)
        {
            for(float j = i == 0.0f ? 2.0f : 0.0f; j <= 2.0f; j += 2.0f)
            {
                batch.DrawString(font, _text, pos + new Vector2(i, j), _bgcolor ?? Game1.textShadowColor);                    
            }
        }
        batch.DrawString(font, _text, pos, _color ?? Game1.textColor);
    }

    public virtual int TextWidth(SpriteFont font)
    {
        return (int) font.MeasureString(_text).X;
    }

    public virtual int TextHeight(SpriteFont font)
    {
        return (int) font.MeasureString(_text).Y;
    }
}
