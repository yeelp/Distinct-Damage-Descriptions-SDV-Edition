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

    public DamageCategory Damage { get; set; } = new();

    public ResistCategory Resistances { get; set; } = new();

    public CompatCategory Compat { get; set; } = new();

    public DamageFloorRule DamageFloorRule { get; set; } = DamageFloorRule.MIN_0_BOTH;
}