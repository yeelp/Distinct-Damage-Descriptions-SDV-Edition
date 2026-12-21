using Microsoft.Xna.Framework.Input;

namespace DistinctDamageDescriptionsSDV.TooltipSystem;
internal interface IKeyTooltip
{
    bool IsKeyHeldDown(KeyboardState state);

    IText GetKeyText();
}