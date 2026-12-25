namespace FftStoryRecruits.Adapters.Memory;

public enum FingerprintMatchStatus
{
    NotFound,
    Unique,
    Ambiguous
}

public sealed class FingerprintMatchResult
{
    public FingerprintMatchResult(IReadOnlyList<int> slotIndices)
    {
        ArgumentNullException.ThrowIfNull(slotIndices);
        SlotIndices = slotIndices;
        Status = slotIndices.Count switch
        {
            0 => FingerprintMatchStatus.NotFound,
            1 => FingerprintMatchStatus.Unique,
            _ => FingerprintMatchStatus.Ambiguous
        };
    }

    public FingerprintMatchStatus Status { get; }

    public IReadOnlyList<int> SlotIndices { get; }
}
