using DistinctDamageDescriptionsSDV.Lib;

using StardewValley;
using StardewValley.Projectiles;

namespace DistinctDamageDescriptionsSDV.DamageCalculation.Impl;

public sealed class ContextClassifier : IContextClassifier
{
    public DamageContext Classify(Character? attacker, Character defender)
    {
        DamageContext.Participant defenderParticipant = DamageContext.Participant.CreateParticipant(defender, false);
        LogParticipantInfo(defenderParticipant, "Defender");
        DamageContext.Participant? attackerParticipant;
        if(attacker is not null)
        {
            attackerParticipant = DamageContext.Participant.CreateParticipant(attacker, true);
            LogParticipantInfo(attackerParticipant, "Attacker");
            return new(attackerParticipant, defenderParticipant);
        }
        Logger.GetInstance().Debug("No attacker participant present...");
        return new(defenderParticipant);
    }

    public DamageContext Classify(Projectile projectile, Character defender)
    {
        DamageContext.Participant defenderParticipant = DamageContext.Participant.CreateParticipant(defender, false);
        LogParticipantInfo(defenderParticipant, "Defender");
        DamageContext.ProjectileContext proj = new(projectile);
        Logger.GetInstance().Debug(proj.ToString());
        return new(proj, defenderParticipant);
    }

    private static void LogParticipantInfo(DamageContext.Participant p, string type)
    {
        Logger.GetInstance().Debug($"{type} Participant: {p}");
    }
}