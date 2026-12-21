using DistinctDamageDescriptionsSDV.Config.Compat;
using DistinctDamageDescriptionsSDV.Config.Damage;
using DistinctDamageDescriptionsSDV.Config.Resists;
using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.Config;
public sealed class ModConfig
{
    public bool SuppressWarnings { get; set; } = false;

    public bool DebugMode { get; set; } = false;

    public bool DebugHarmony { get; set; } = false;

    public DamageCategory Damage { get; } = new();

    public ResistCategory Resistances { get; } = new();

    public CompatCategory Compat { get; } = new();

    public DamageFloorRule DamageFloorRule { get; set; } = DamageFloorRule.MIN_0_BOTH;
}