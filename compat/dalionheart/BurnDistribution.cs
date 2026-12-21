using DistinctDamageDescriptionsSDV.API;
using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Config.Reader;
using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.Compat.Dalionheart;

public sealed class BurnDistribution : IPredefinedDistribution
{
    public static bool FarmerBurning { get; set; }
    private static IDamageDistribution? _Dist;
    private static readonly IDDDConfigReader READER = new SingleDamageDistributionConfigReader("Burn Distribution", () => DistinctDamageDescriptions.Config.Compat.DaLionHeart.BurnDistribution, () => DefaultValues.BURN_DAMAGE, (dist) => _Dist = dist);

    public Maybe<IDamageDistribution> GetDamageDistribution(DamageContext context)
    {
        if(FarmerBurning)
        {
            return Maybe<IDamageDistribution>.Is(_Dist!);
        }
        return Maybe<IDamageDistribution>.Empty();
    }

    public string GetName()
    {
        return "Burning";
    }

    public bool IsEnabled()
    {
        return DistinctDamageDescriptions.Config.Compat.DaLionHeart.EnableBurnDistribution;
    }

    public int Priority()
    {
        return int.MaxValue;
    }

    Maybe<IDDDConfigReader> IPredefinedDistribution.GetConfigReaderInstance()
    {
        return Maybe<IDDDConfigReader>.Is(READER);
    }
}