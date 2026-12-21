using System.Collections.Generic;

using DistinctDamageDescriptionsSDV.Compat.Dalionheart;
using DistinctDamageDescriptionsSDV.Compat.GMCM;

using HarmonyLib;

using StardewModdingAPI;

using StardewValley.Extensions;

namespace DistinctDamageDescriptionsSDV.Compat;

public sealed class CompatManager
{
    private static readonly ISet<ICompat> COMPATS = new HashSet<ICompat>();

    static CompatManager()
    {
        COMPATS.Add(new DaLionHeartCompat());
        COMPATS.Add(new GMCMCompat());
    }

    public static void CheckCompat(IModHelper helper)
    {
        COMPATS.RemoveWhere((compat) => !helper.ModRegistry.IsLoaded(compat.Id));
        COMPATS.Do((compat) => Logger.GetInstance().Info($"DDD found {compat.Name}!"));
    }

    public static void Init(IModHelper helper)
    {
        COMPATS.Do((compat) => compat.Init(helper));
    }

    public static void Patch(HarmonyLib.Harmony harmony)
    {
        COMPATS.Do((compat) => compat.Patch(harmony));
    }
}