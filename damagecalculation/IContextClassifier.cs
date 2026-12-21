using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.DamageCalculation;

public interface IContextClassifier
{
    DamageContext Classify(Character? attacker, Character defender);

    DamageContext Classify(Projectile projectile, Character defender);

    DamageContext Classify(Character defender)
    {
        return Classify(null as Character, defender);
    }
}