using StardewValley;

namespace DistinctDamageDescriptionsSDV.Harmony;
//to disable nameing rule convention violations; we need drawTooltip spelt as is.
#pragma warning disable IDE1006
public interface ITooltipPatchable<T> where T : Item
{
    static void drawTooltip()
    {
        //nothing
    }

    static void getExtraSpaceNeededForTooltipSpecialIcons()
    {
        //nothing
    }
}