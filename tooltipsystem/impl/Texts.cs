
using System.Collections.Generic;
using System.Linq;

using DistinctDamageDescriptionsSDV.API;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DistinctDamageDescriptionsSDV.TooltipSystem.Impl;

internal class BasicText : AbstractText
{
    private static readonly Color BG_COLOR = new(247, 185, 112);
    internal BasicText(string text, Color color) : base(text, color, new(DarkenAverage(color.R, BG_COLOR.R), DarkenAverage(color.G, BG_COLOR.G), DarkenAverage(color.B, BG_COLOR.B))) {}

    internal BasicText(string text) : base(text) {}

    private static int DarkenAverage(int a, int b)
    {
        return (int) (0.4f * a + 0.3f * b);
    }
}

internal sealed class EndText : BasicText
{
    internal EndText(string text) : base(text) {}

    internal EndText(string text, Color color) : base(text, color) {}

    public override void DrawText(SpriteBatch batch, ref int x, ref int y, SpriteFont font)
    {
        base.DrawText(batch, ref x, ref y, font);
        y += TextHeight(font) + 4;
    }
}

internal sealed class NumberText : AbstractText
{
    internal NumberText(float num) : base($"{(num * 100f).ToString("0.##")}%") {}

    public override int TextWidth(SpriteFont font)
    {
        return (int) font.MeasureString("100.00%").X;
    }
}

internal sealed class HeaderText : IText
{
    private readonly IText _header;
    private readonly IText? _suffix;

    internal HeaderText(string header)
    {
        _header = new EndText(header);
    }

    internal HeaderText(string header, IText suffix)
    {
        _header = new BasicText(header);
        _suffix = suffix;
    }

    public void DrawText(SpriteBatch batch, ref int x, ref int y, SpriteFont font)
    {
        _header.DrawText(batch, ref x, ref y, font);
        int xpad = _header.TextWidth(font) + (int) font.MeasureString(" ").X;
        x += xpad;
        _suffix?.DrawText(batch, ref x, ref y, font);
        x -= xpad;
    }

    public int TextHeight(SpriteFont font)
    {
        return _header.TextHeight(font);
    }

    public int TextWidth(SpriteFont font)
    {
        return _header.TextWidth(font) + _suffix?.TextWidth(font) ?? 0;
    }
}

internal sealed class DamageTypeWeightText : IText
{
    private readonly IText _number, _type, _suffix;

    public DamageTypeWeightText(IDDDDamageType type, float weight, string suffix)
    {
        _number = new NumberText(weight);
        _type = new BasicText(type.GetDisplayName(), type.GetDisplayColour());
        _suffix = new EndText(suffix);
    }

    public void DrawText(SpriteBatch batch, ref int x, ref int y, SpriteFont font)
    {
        _number.DrawText(batch, ref x, ref y, font);
        int xpad = _number.TextWidth(font);
        x += xpad;
        _type.DrawText(batch, ref x, ref y, font);
        int xpad2 = _type.TextWidth(font) + (int) font.MeasureString(" ").X;
        x += xpad2;
        _suffix.DrawText(batch, ref x, ref y, font);
        x -= xpad + xpad2;
    }

    public int TextHeight(SpriteFont font)
    {
        return _number.TextHeight(font);
    }

    public int TextWidth(SpriteFont font)
    {
        return GetTexts().Sum((t) => t.TextWidth(font));
    }

    private IEnumerable<IText> GetTexts()
    {
        return new List<IText>{_number, _type, _suffix};
    }
}