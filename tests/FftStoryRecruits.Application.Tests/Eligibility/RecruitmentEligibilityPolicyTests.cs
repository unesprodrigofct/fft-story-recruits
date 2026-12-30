using FftStoryRecruits.Application.Eligibility;
using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Application.Tests.Eligibility;

public sealed class RecruitmentEligibilityPolicyTests
{
    [Fact]
    public void EligibilityAssessment_rejects_a_null_character_id()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new EligibilityAssessment(null!, EligibilityOutcome.Eligible));
    }

    [Theory]
    [InlineData(RosterObservation.Recruited, EligibilityOutcome.Eligible)]
    [InlineData(RosterObservation.Guest, EligibilityOutcome.NotRecruited)]
    [InlineData(RosterObservation.Absent, EligibilityOutcome.NotRecruited)]
    [InlineData(RosterObservation.Unavailable, EligibilityOutcome.StateUnavailable)]
    [InlineData((RosterObservation)999, EligibilityOutcome.StateUnavailable)]
    public void Evaluate_returns_the_expected_fail_closed_outcome(
        RosterObservation observation,
        EligibilityOutcome expectedOutcome)
    {
        var characterId = new CharacterId("delita");

        var assessment = RecruitmentEligibilityPolicy.Evaluate(characterId, observation);

        Assert.Equal(expectedOutcome, assessment.Outcome);
        Assert.Equal(characterId, assessment.CharacterId);
    }
}
