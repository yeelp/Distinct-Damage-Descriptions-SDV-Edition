using StardewValley;

namespace DistinctDamageDescriptionsSDV.Compat.Dalionheart;

public sealed class BuffUpdatePatcher
{
    public static void OnUpdatePre(Buff __instance)
    {
        BurnDistribution.FarmerBurning = __instance.id == Buff.goblinsCurse;
    }

    public static void OnUpdatePost()
    {
        BurnDistribution.FarmerBurning = false;
    }
}