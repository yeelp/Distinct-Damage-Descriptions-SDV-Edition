namespace DistinctDamageDescriptionsSDV.Config.Compat;

public sealed class DaLionHeartCategory
{
    public bool EnableBurnDistribution { get; set; } = true;

    public string BurnDistribution { get; set; } = DefaultValues.BURN_DAMAGE;
}