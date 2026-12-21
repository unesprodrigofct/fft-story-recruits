namespace FftStoryRecruits.Adapters.Memory;

public static class UniqueSignatureScanner
{
    public static SignatureMatch Find(IReadOnlyList<byte[]> executableSections, MaskedBytePattern pattern)
    {
        ArgumentNullException.ThrowIfNull(executableSections);
        ArgumentNullException.ThrowIfNull(pattern);

        SignatureMatch? match = null;
        var matchCount = 0;
        for (var sectionIndex = 0; sectionIndex < executableSections.Count; sectionIndex++)
        {
            var section = executableSections[sectionIndex]
                ?? throw new ArgumentException("Executable sections cannot contain null.", nameof(executableSections));
            for (var offset = 0; offset <= section.Length - pattern.Length; offset++)
            {
                if (!pattern.Matches(section.AsSpan(offset)))
                {
                    continue;
                }

                match = new SignatureMatch(sectionIndex, offset);
                matchCount++;
            }
        }

        return matchCount switch
        {
            0 => throw new SignatureNotFoundException(),
            1 => match!.Value,
            _ => throw new AmbiguousSignatureException(matchCount)
        };
    }
}
