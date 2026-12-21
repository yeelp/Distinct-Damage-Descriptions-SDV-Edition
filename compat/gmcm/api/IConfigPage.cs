using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat.GMCM.API;

internal interface IConfigPage
{
    string Title { get; }

    string? Description { get; }

    IConfigPage? Parent { get; set; }

    IEnumerable<IConfigPage> Children { get; }

    string GetPageID();

    void AddPage(IManifest manifest, IGenericModConfigMenuApi menu);

    void AddSubPage(IManifest manifest, IConfigPage page, IGenericModConfigMenuApi menu);

    void ProcessMouseButtonPress(GMCMCompat.MouseButton button, Vector2 cursorPos);

    void ProcessRawKeyboardInput(Keys input);
}