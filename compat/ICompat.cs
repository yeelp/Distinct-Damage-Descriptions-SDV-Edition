using StardewModdingAPI;

namespace DistinctDamageDescriptionsSDV.Compat;

public interface ICompat
{
    string Id { get; }
    string Name { get; }

    void Init(IModHelper helper);

    virtual void Patch(HarmonyLib.Harmony harmony)
    {
        
    }
}