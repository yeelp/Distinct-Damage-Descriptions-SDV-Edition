using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using StardewModdingAPI;

using StardewValley;
using StardewValley.Menus;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal abstract class AbstractConfigListOption : AbstractConfigOption<string>
{
    internal static readonly int HEIGHT = 60, WIDTH = 600;
    private static readonly int PADDING = 32;
    private static readonly Vector2 TEXT_OFFSET = new(16, 12);

    private abstract class Button
    {
        private static readonly Vector2 INFLATE_ON_HOVER_AMOUNT = new(4, 4);
        private Rectangle _bounds;

        protected abstract void ActionPerformed(AbstractConfigListPage parent, AbstractConfigListOption owner);

        protected abstract string Text { get; }

        protected abstract Color Color { get; }

        internal int Width { 
            get { 
                return _bounds.Width;
            }
        }

        internal void Draw(SpriteBatch batch, Vector2 pos, Vector2 mousePos)
        {
            _bounds = new((int) pos.X, (int) pos.Y, HEIGHT, HEIGHT);
            Rectangle drawBounds = _bounds;
            Vector2 textOffset = new(20, 18);
            if(_bounds.Contains(mousePos.X, mousePos.Y))
            {
                drawBounds.Inflate(INFLATE_ON_HOVER_AMOUNT.X, INFLATE_ON_HOVER_AMOUNT.Y);
                pos -= INFLATE_ON_HOVER_AMOUNT / 2;
                textOffset += INFLATE_ON_HOVER_AMOUNT / 2;
            }
            IClickableMenu.drawTextureBox(batch, Game1.menuTexture, new Rectangle(0, 256, HEIGHT, HEIGHT), (int) pos.X, (int) pos.Y, drawBounds.Width, drawBounds.Height, Color.White);
            batch.DrawString(Game1.smallFont, Text, pos + textOffset, Color); 
        }

        internal void TryClick(AbstractConfigListPage parent, AbstractConfigListOption owner, Vector2 pos)
        {
            if(_bounds.Contains(pos))
            {
                ActionPerformed(parent, owner);
            }
        }
    }

    private sealed class AddButton : Button
    {
        protected override string Text => "+";

        protected override Color Color => Color.Green;

        protected override void ActionPerformed(AbstractConfigListPage parent, AbstractConfigListOption owner)
        {
            Logger.GetInstance().Debug("Add Pressed!");
            Game1.playSound("coin");
            parent.InsertOptionAt(owner.Index);
        }

        internal void ForceActionPerformed(AbstractConfigListPage parent, AbstractConfigListOption owner)
        {
            ActionPerformed(parent, owner);
        }
    }

    private sealed class RemoveButton : Button
    {
        protected override string Text => "-";

        protected override Color Color => Color.Red;

        protected override void ActionPerformed(AbstractConfigListPage parent, AbstractConfigListOption owner)
        {
            Logger.GetInstance().Debug("Remove Pressed!");
            Game1.playSound("tinyWhip");
            parent.RemoveOptionAt(owner.Index);
        }
    }

    private readonly TextBox _textbox;
    private readonly AddButton _add;
    private readonly RemoveButton _remove;
    internal int Index { get; set; }

    internal AbstractConfigListOption(int index, int width, int height, Func<string> getVal) : base("", null!, (string?) null!, getVal, (s) => {})
    {
        _textbox = new(null, null, Game1.dialogueFont, Game1.textColor)
        {
            Width = width,
            Height = height,
            limitWidth = false,
            Text = getVal()
        };
        _add = new();
        _remove = new();
        Index = index;
    }

    internal AbstractConfigListOption(int index, Func<string> getVal) : this(index, WIDTH, HEIGHT, getVal) {}

    public override void AddConfigOptionAfterDescription(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        return;
    }

    public string GetTextboxContents()
    {
        return _textbox.Text;
    }

    internal void Draw(SpriteBatch batch, Vector2 pos)
    {
        //borrowing from GMCM ModConfigMenu+WideTextbox, assuming that the source rectangle here is the tex coords.
        pos = new(pos.X - _textbox.Width / 2, pos.Y);
        _textbox.X = (int) pos.X;
        _textbox.Y = (int) pos.Y;
        IClickableMenu.drawTextureBox(batch, Game1.menuTexture, new Rectangle(0, 256, HEIGHT, HEIGHT), (int) pos.X, (int) pos.Y, _textbox.Width, _textbox.Height, Color.White);
        string text = _textbox.Text;
        Vector2 textSize;
        int maxWidth = _textbox.Width - PADDING; //margins
        for(textSize = Game1.smallFont.MeasureString(_textbox.Text); textSize.X > maxWidth; text = _textbox.Selected ? text[1..] : text[..(text.Length-1)], textSize = Game1.smallFont.MeasureString(text));
        if(DateTime.UtcNow.Millisecond % 1000 >= 500 && _textbox.Selected)
        {
            batch.Draw(Game1.staminaRect, new Rectangle((int) pos.X + (int) TEXT_OFFSET.X + (int) textSize.X, (int) pos.Y + 8, 4, 32), Game1.textColor);
        }
        batch.DrawString(Game1.smallFont, text, pos + TEXT_OFFSET, Game1.textColor);
        Vector2 mousePos = new(Game1.getMouseX(), Game1.getMouseY());
        Vector2 buttonPos = new(pos.X + _textbox.Width + 20, pos.Y);
        _add.Draw(batch, buttonPos, mousePos);
        buttonPos = new((int) (buttonPos.X + 1.3*_add.Width), buttonPos.Y);
        _remove.Draw(batch, buttonPos, mousePos);
    }

    internal void OnClick(AbstractConfigListPage parent, Vector2 pos)
    {
        if(_textbox.X < pos.X && pos.X < _textbox.X + _textbox.Width && _textbox.Y < pos.Y && pos.Y < _textbox.Y + _textbox.Height)
        {
            Logger.GetInstance().Debug($"Clicked Textbox with contents: {_textbox.Text}");
            Select();
        }
        else
        {
            Deselect();
            _add.TryClick(parent, this, pos);
            _remove.TryClick(parent, this, pos);
        }
    }

    internal bool IsSelected()
    {
        return _textbox.Selected;
    }

    internal void Select()
    {
        _textbox.Selected = true;
    }

    internal void Deselect()
    {
        _textbox.Selected = false;
    }

    internal void EnterPressed(AbstractConfigListPage parent)
    {
        _add.ForceActionPerformed(parent, this);
    }

    internal bool Validate()
    {
        return Validate(GetTextboxContents());
    }
}