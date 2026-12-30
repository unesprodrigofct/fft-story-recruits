using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Application.Eligibility;

public enum EligibilityOutcome
{
    Eligible,
    NotRecruited,
    StateUnavailable
}

public sealed record EligibilityAssessment(CharacterId CharacterId, EligibilityOutcome Outcome);

public static class RecruitmentEligibilityPolicy
{
    public static EligibilityAssessment Evaluate(CharacterId characterId, RosterObservation observation)
    {
        ArgumentNullException.ThrowIfNull(characterId);

        var outcome = observation switch
        {
            RosterObservation.Recruited => EligibilityOutcome.Eligible,
            RosterObservation.Guest or RosterObservation.Absent => EligibilityOutcome.NotRecruited,
            _ => EligibilityOutcome.StateUnavailable
        };

        return new EligibilityAssessment(characterId, outcome);
    }
}
