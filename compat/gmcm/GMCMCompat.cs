using DistinctDamageDescriptionsSDV.Compat.GMCM.API;
using DistinctDamageDescriptionsSDV.Compat.GMCM.API.Impl;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Config.Reader;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM;

public sealed class GMCMCompat : ICompat
{
    public string Id => "spacechase0.GenericModConfigMenu";

    public string Name => "Generic Mod Config Menu";

    private IGenericModConfigMenuApi? Api;

    private readonly CorePage Core = new();

    public void Init(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += (sender, args) => OnGameLaunched(helper);
        helper.Events.Input.ButtonPressed += (sender, args) => OnButtonPress(args);
    }

    private void OnGameLaunched(IModHelper helper)
    {
        Api = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(Id);
        if(Api is null)
        {
            return;
        }
        Api.Register(mod: DistinctDamageDescriptions.Instance.ModManifest, 
            reset: () => DistinctDamageDescriptions.Config = new ModConfig(),
            save: () => {
                helper.WriteConfig(DistinctDamageDescriptions.Config);
                DDDConfigurations.Reset();
                DDDConfigLoader.ReadConfig();
            });
        Core.AddPage(DistinctDamageDescriptions.Instance.ModManifest, Api);
    }

    public enum MouseButton
    {
        LEFT,
        RIGHT,
        MIDDLE
    }

    private static MouseButton? ParseMouseButtonInput(SButton button)
    {
        if(button == SButton.MouseLeft)
        {
            return MouseButton.LEFT;
        }
        else if(button == SButton.MouseRight)
        {
            return MouseButton.RIGHT;
        }
        else if(button == SButton.MouseMiddle)
        {
            return MouseButton.MIDDLE;
        }
        return null;
    }

    private void OnButtonPress(ButtonPressedEventArgs args)
    {
        if(Api == null)
        {
            return;
        }
        Api.TryGetCurrentMenu(out IManifest? manifest, out string? page);
        if(manifest?.UniqueID != DistinctDamageDescriptions.Instance.ModManifest.UniqueID)
        {
            return;
        }
        if(page == null)
        {
            return;
        }
        SButton button = args.Button;
        MouseButton? mouseInput = ParseMouseButtonInput(button);
        IConfigPage? curr = FindConfigPageWithID(Core, page);
        if(mouseInput != null)
        {
            curr?.ProcessMouseButtonPress((MouseButton) mouseInput, Mouse.GetState().Position.ToVector2());
        }
        else if(button.TryGetKeyboard(out Keys key))
        {
            curr?.ProcessRawKeyboardInput((char) key);
        }
    }

    static IConfigPage? FindConfigPageWithID(IConfigPage root, string id)
    {
        if(root.GetPageID().Equals(id))
        {
            return root;
        }
        foreach(IConfigPage page in root.Children)
        {
            IConfigPage? result = FindConfigPageWithID(page, id);
            if(result != null)
            {
                return result;
            }
        }
        return null;
    }
}