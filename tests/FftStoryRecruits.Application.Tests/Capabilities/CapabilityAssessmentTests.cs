using FftStoryRecruits.Application.Capabilities;
using Xunit;

namespace FftStoryRecruits.Application.Tests.Capabilities;

public sealed class CapabilityAssessmentTests
{
    [Fact]
    public void Ready_has_no_reason_code()
    {
        var assessment = CapabilityAssessment.Ready();

        Assert.Equal(CapabilityReadiness.Ready, assessment.Readiness);
        Assert.Null(assessment.ReasonCode);
    }

    [Fact]
    public void NotReady_preserves_its_reason_code()
    {
        var assessment = CapabilityAssessment.NotReady("event-trigger-unverified");

        Assert.Equal(CapabilityReadiness.NotReady, assessment.Readiness);
        Assert.Equal("event-trigger-unverified", assessment.ReasonCode);
    }

    [Fact]
    public void Unsupported_preserves_its_distinct_reason_code()
    {
        var assessment = CapabilityAssessment.Unsupported("event-hook-unsupported");

        Assert.Equal(CapabilityReadiness.Unsupported, assessment.Readiness);
        Assert.Equal("event-hook-unsupported", assessment.ReasonCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void NotReady_rejects_blank_reason_codes(string reasonCode)
    {
        Assert.ThrowsAny<ArgumentException>(() => CapabilityAssessment.NotReady(reasonCode));
    }

    [Fact]
    public void Unsupported_rejects_null_reason_code()
    {
        Assert.ThrowsAny<ArgumentException>(() => CapabilityAssessment.Unsupported(null!));
    }
}
