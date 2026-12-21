using DistinctDamageDescriptionsSDV.Harmony;
using DistinctDamageDescriptionsSDV.Registries;

using HarmonyLib;
using StardewModdingAPI;
using StardewValley;

namespace DistinctDamageDescriptionsSDV.Compat.Dalionheart;

public sealed class DaLionHeartCompat : ICompat
{
    public string Id => "DaLion.Core";

    public string Name => "DaLionHeart";

    public void Init(IModHelper helper)
    {
        DDDRegistries.Distributions.Register(new BurnDistribution());
    }

    public void Patch(HarmonyLib.Harmony harmony)
    {
        harmony.Patch(
            original: DDDHarmonyUtils.GetMethodInfo<Buff>(nameof(Buff.update)),
            prefix: new HarmonyMethod(typeof(BuffUpdatePatcher), nameof(BuffUpdatePatcher.OnUpdatePre)),
            postfix: new HarmonyMethod(typeof(BuffUpdatePatcher), nameof(BuffUpdatePatcher.OnUpdatePost))
        );
    }
}