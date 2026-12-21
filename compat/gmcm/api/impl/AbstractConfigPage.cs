using System.Collections.Generic;
using Microsoft.Xna.Framework;
using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;

internal abstract class AbstractConfigPage : IConfigPage
{
    private readonly string _title;
    private readonly string? _desc;
    private IConfigPage? _parent = null;
    private ISet<IConfigPage> _children = new HashSet<IConfigPage>();

    internal AbstractConfigPage(string title, string? desc)
    {
        _title = title;
        _desc = desc;
    }

    internal AbstractConfigPage(string title) : this(title, null) {}

    public string Title => _title;

    public string? Description => _desc;

    public IConfigPage? Parent { get => _parent; set => _parent = value; }

    public IEnumerable<IConfigPage> Children => _children;

    public virtual string GetPageID()
    {
        return Title;
    }

    public virtual void AddPage(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        menu.AddPage(
            mod: manifest,
            pageId: GetPageID(),
            pageTitle: () => Title
        );
        PopulatePage(manifest, menu);
    }

    public void AddSubPage(IManifest manifest, IConfigPage page, IGenericModConfigMenuApi menu)
    {
        page.Parent = this;
        _children.Add(page);
        page.AddPage(manifest, menu);
        SwitchBackToSelf(manifest, menu);
        #pragma warning disable CS8604 //GMCM allows null tooltip argument
        menu.AddPageLink(manifest, page.GetPageID(), () => page.Title, page.Description is null ? null : () => page.Description);
        #pragma warning restore CS8604
    }

    public virtual void ProcessMouseButtonPress(GMCMCompat.MouseButton button, Vector2 cursorPos)
    {
        return;
    }

    public void ProcessRawKeyboardInput(char input)
    {
        if(char.IsControl(input))
        {
            return;
        }
        ProcessFilteredKeyboardInput(input);
    }

    protected virtual void ProcessFilteredKeyboardInput(char input)
    {
        //nothing as default, meant for overrides
    }

    protected virtual void SwitchBackToSelf(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        menu.AddPage(manifest, GetPageID(), () => Title);
    }

    protected void PopulatePage(IManifest manifest, IGenericModConfigMenuApi menu)
    {
        AddConfigOptions(manifest, menu);
        if(Parent is not null)
        {
            menu.AddPageLink(manifest, Parent.GetPageID(), () => "Back");
        }
    }

    protected abstract void AddConfigOptions(IManifest manifest, IGenericModConfigMenuApi menu);

}