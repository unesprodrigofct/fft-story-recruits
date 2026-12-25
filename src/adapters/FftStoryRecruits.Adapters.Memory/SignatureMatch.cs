namespace FftStoryRecruits.Adapters.Memory;

public readonly record struct SignatureMatch(int SectionIndex, int Offset);

public sealed class SignatureNotFoundException()
    : InvalidOperationException("The signature was not found in any scanned section.");

public sealed class AmbiguousSignatureException(int matches)
    : InvalidOperationException($"The signature matched {matches} locations; exactly one is required.");
