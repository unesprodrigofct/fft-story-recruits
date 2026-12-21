namespace FftStoryRecruits.Adapters.Memory;

public static class RosterFingerprintMatcher
{
    private const int SlotCount = 54;
    private const int SlotSize = 0x258;
    private const int EmptyMarkerOffset = 0x01;
    private const byte EmptyMarker = 0xFF;

    public static FingerprintMatchResult Find(ReadOnlySpan<byte> roster, UnitFingerprint fingerprint)
    {
        if (roster.Length != SlotCount * SlotSize)
        {
            throw new ArgumentException(
                $"Roster snapshot must contain exactly {SlotCount * SlotSize} bytes.",
                nameof(roster));
        }

        var matches = new List<int>();
        for (var slotIndex = 0; slotIndex < SlotCount; slotIndex++)
        {
            var slot = roster.Slice(slotIndex * SlotSize, SlotSize);
            if (slot[EmptyMarkerOffset] == EmptyMarker)
            {
                continue;
            }

            if (UnitFingerprintParser.FromRosterUnit(slot).Equals(fingerprint))
            {
                matches.Add(slotIndex);
            }
        }

        return new FingerprintMatchResult(matches.AsReadOnly());
    }
}
