using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal abstract class AbstractConfigListPage : AbstractConfigPage
{
    private static readonly string BASE_DESCRIPTION = new string[]
    {
        "Click the '+' and '-' buttons to add and remove elements from this list as you need.",
        "When you click 'Save', all the items in the list are validated, and empty/invalid entries are removed.",
        "Clicking '-' on the last item will instead just erase it.",
        "Clicking 'Save' with only invalid entries will also just erase them.",
        "If you don't 'Save', none of the changes you make will be stored, remember to save!"
    }.Aggregate((s1, s2) => s1 + Environment.NewLine + s2);

    private readonly Func<string[]> _getter;

    private readonly Action<string[]> _setter;

    private readonly string? _detailedDescription;

    private AbstractConfigListOption[]? _options;

    private string[]? _cachedValues;

    protected AbstractConfigListPage(string title, string? desc, string[] detailedDescription, Func<string[]> getVal, Action<string[]> setVal) : base(title, desc)
    {
        _getter = getVal;
        _setter = setVal;
        _detailedDescription = detailedDescription.Length > 0 ? detailedDescription.Aggregate((s1, s2) => s1 + Environment.NewLine + s2) + Environment.NewLine + BASE_DESCRIPTION : BASE_DESCRIPTION;
    }

    protected override void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        if(_detailedDescription != null)
        {
            menu.AddParagraph(manifest, () => _detailedDescription);
        }
        menu.AddComplexOption(
            mod: manifest, 
            name: () => "",
            draw: Draw,
            tooltip: null!,
            beforeMenuOpened: Load,
            beforeSave: ValidateAndSave,
            afterSave: null,
            beforeReset: null,
            afterReset: null,
            beforeMenuClosed: null,
            height: () => 65 * _options?.Length ?? 1
        );
    }

    internal void Load()
    {
        _cachedValues = _getter();
        _options = _getter().Select((s, i) => CreateConfigListOption(s, i)).ToArray();
    }

    internal void ValidateAndSave()
    {
        List<AbstractConfigListOption> validated = new();
        ActOnOptions((options) =>
        {
            foreach(AbstractConfigListOption option in options)
            {
                if(option.Validate())
                {
                    validated.Add(option);
                }
            }
            return null;
        });
        _options = validated.ToArray();
        _cachedValues = _options.Select((option) => option.GetTextboxContents().Trim()).ToArray();
        _setter(_cachedValues);
        if(_options.Length == 0)
        {
            _options = new AbstractConfigListOption[] {
                CreateConfigListOption("", 0)
            };
        }
    }

    internal abstract AbstractConfigListOption CreateConfigListOption(string v, int index);

    internal void Draw(SpriteBatch batch, Vector2 pos)
    {
        ActOnOptions((options) =>
        {
            foreach(AbstractConfigListOption option in options)
            {
                option.Draw(batch, pos);
                pos.Y += AbstractConfigListOption.HEIGHT + 5;
            }
            return null;
        });
    }

    public override void ProcessMouseButtonPress(GMCMCompat.MouseButton button, Vector2 cursorPos)
    {
        if(button == GMCMCompat.MouseButton.LEFT && _options != null)
        {
            foreach(AbstractConfigListOption option in _options)
            {
                option.OnClick(this, cursorPos);
            }
        }
    }

    internal void InsertOptionAt(int index)
    {
        ActOnOptions((options) =>
        {
            AbstractConfigListOption[] result = new AbstractConfigListOption[options.Length + 1];
            string[] newValues = new string[_cachedValues?.Length + 1 ?? 1];
            for(int i = 0; i < options.Length; i++)
            {
                if(i <= index)
                {
                    result[i] = options[i];
                    newValues[i] = options[i].GetValue();
                }
                else
                {
                    result[i + 1] = options[i];
                    result[i + 1].Index++;
                    newValues[i + 1] = options[i].GetValue();
                }
            }
            newValues[index + 1] = "";
            _cachedValues = newValues;
            result[index + 1] = CreateConfigListOption("", index + 1);
            return result;
        });
    }

    internal void RemoveOptionAt(int index)
    {
        ActOnOptions((options) =>
        {
            if(options.Length == 1)
            {
                _cachedValues = new string[1];
                AbstractConfigListOption[] r = new AbstractConfigListOption[1];
                r[0] = CreateConfigListOption("", 0);
                return r;
            }
            AbstractConfigListOption[] result = new AbstractConfigListOption[options.Length - 1];
            string[] newValues = new string[_cachedValues?.Length - 1 ?? 1];
            for(int i = 0; i < options.Length - 1; i++)
            {
                if(i < index)
                {
                    result[i] = options[i];
                    newValues[i] = options[i].GetValue();
                }
                else
                {
                    result[i] = options[i + 1];
                    result[i].Index--;
                    newValues[i] = options[i + 1].GetValue();
                }
            }
            _cachedValues = newValues;
            return result;
        });
    }

    private void ActOnOptions(Func<AbstractConfigListOption[], AbstractConfigListOption[]?> action)
    {
        _options ??= new AbstractConfigListOption[]
        {
            CreateConfigListOption("", 0)
        };
        AbstractConfigListOption[]? result = action(_options);
        if(result != null)
        {
            _options = result;
        }
    }
}