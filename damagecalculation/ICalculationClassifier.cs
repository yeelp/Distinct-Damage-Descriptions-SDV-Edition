using DistinctDamageDescriptionsSDV.Lib;

namespace DistinctDamageDescriptionsSDV.DamageCalculation;

public interface ICalculationClassifier<T>
{
    T Classify(DamageContext ctx); 
}