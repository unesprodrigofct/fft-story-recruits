namespace FftStoryRecruits.Application.Capabilities;

public enum CapabilityReadiness
{
    Ready,
    NotReady,
    Unsupported
}

public sealed record CapabilityAssessment
{
    public CapabilityReadiness Readiness { get; }

    public string? ReasonCode { get; }

    private CapabilityAssessment(CapabilityReadiness readiness, string? reasonCode)
    {
        Readiness = readiness;
        ReasonCode = reasonCode;
    }

    public static CapabilityAssessment Ready() =>
        new(CapabilityReadiness.Ready, null);

    public static CapabilityAssessment NotReady(string reasonCode) =>
        new(CapabilityReadiness.NotReady, ValidateReasonCode(reasonCode));

    public static CapabilityAssessment Unsupported(string reasonCode) =>
        new(CapabilityReadiness.Unsupported, ValidateReasonCode(reasonCode));

    private static string ValidateReasonCode(string reasonCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reasonCode);
        return reasonCode;
    }
}
