using System;

using DistinctDamageDescriptionsSDV.Config;
using DistinctDamageDescriptionsSDV.Config.Reader;
using DistinctDamageDescriptionsSDV.DamageCalculation;
using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.API.Impl;

internal abstract class AbstractPredefinedDistribution : IPredefinedDistribution
{
    private readonly CombatCalculations.ContextClue _clue;

    protected AbstractPredefinedDistribution(CombatCalculations.ContextClue clue)
    {
        _clue = clue;
    }
    
    public Maybe<IDamageDistribution> GetDamageDistribution(DamageContext context)
    {
        if(CombatCalculations.IsClue(_clue))
        {
            return Maybe<IDamageDistribution>.Is(GetDamageDistribution()!);
        }
        return Maybe<IDamageDistribution>.Empty();
    }

    public abstract string GetName();

    public abstract bool IsEnabled();

    public abstract int Priority();

    Maybe<IDDDConfigReader> IPredefinedDistribution.GetConfigReaderInstance()
    {
        return Maybe<IDDDConfigReader>.Nullable(GetConfigReader());
    }

    protected abstract IDamageDistribution? GetDamageDistribution();

    protected abstract IDDDConfigReader? GetConfigReader();
}

internal sealed class FallDistribution : AbstractPredefinedDistribution
{
    public FallDistribution() : base(CombatCalculations.ContextClue.FALL) {}
    public override string GetName()
    {
        return "Falling";
    }

    public override bool IsEnabled()
    {
        return DistinctDamageDescriptions.Config.Damage.FallDamageEnabled;
    }

    public override int Priority()
    {
        return 1;
    }

    protected override IDDDConfigReader? GetConfigReader()
    {
        return null;
    }

    protected override IDamageDistribution? GetDamageDistribution()
    {
        return DamageTypes.BLUDGEONING.GetBaseDistribution();
    }
}

internal sealed class ExplosionDistribution : AbstractPredefinedDistribution
{
    private static IDamageDistribution? _Dist;

    private static readonly IDDDConfigReader READER = new SingleDamageDistributionConfigReader("Explosion Distribution", () => DistinctDamageDescriptions.Config.Damage.ExplosionDistribution, () => DefaultValues.EXPLOSION_DIST, (dist) => _Dist = dist);

    public ExplosionDistribution() : base(CombatCalculations.ContextClue.BOMB) {}

    public override string GetName()
    {
        return "Explosion";
    }

    public override bool IsEnabled()
    {
        return DistinctDamageDescriptions.Config.Damage.ExplosionDamageEnabled;
    }

    public override int Priority()
    {
        return 0;
    }

    protected override IDDDConfigReader GetConfigReader()
    {
        return READER;
    }

    protected override IDamageDistribution? GetDamageDistribution()
    {
        return _Dist;
    }
}

internal sealed class PepperRexFireDistribution : AbstractPredefinedDistribution
{
    private static IDamageDistribution? _Dist;
    private static readonly IDDDConfigReader READER = new SingleDamageDistributionConfigReader("Pepper Rex Fire Breath Distribution", () => DistinctDamageDescriptions.Config.Damage.PepperRexFireDamage, () => DefaultValues.PEPPER_REX_FIRE_BREATH_DAMAGE, (dist) => _Dist = dist);

    public PepperRexFireDistribution() : base(CombatCalculations.ContextClue.FIRE) {}

    public override string GetName()
    {
        return "Pepper Rex Fire Breath";
    }

    public override bool IsEnabled()
    {
        return true;
    }

    public override int Priority()
    {
        return -1;
    }

    protected override IDDDConfigReader GetConfigReader()
    {
        return READER;
    }

    protected override IDamageDistribution? GetDamageDistribution()
    {
        return _Dist;
    }
}

internal sealed class ThornsRingDistribution : AbstractPredefinedDistribution
{
    private static IDamageDistribution? _Dist;
    private static readonly IDDDConfigReader READER = new SingleDamageDistributionConfigReader("Thorns Ring Distribution", () => DistinctDamageDescriptions.Config.Damage.ThornsRingDistribution, () => DefaultValues.THORNS_RING_DAMAGE, (dist) => _Dist = dist);

    public ThornsRingDistribution() : base(CombatCalculations.ContextClue.THORNS) {}

    public override string GetName()
    {
        return "Thorns Ring";
    }

    public override bool IsEnabled()
    {
        return true;
    }

    public override int Priority()
    {
        return int.MaxValue;
    }

    protected override IDamageDistribution? GetDamageDistribution()
    {
        return _Dist;
    }

    protected override IDDDConfigReader GetConfigReader()
    {
        return READER;
    }
}