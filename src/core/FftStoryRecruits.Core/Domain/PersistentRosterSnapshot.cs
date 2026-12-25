namespace FftStoryRecruits.Core.Domain;

public sealed class PersistentRosterSnapshot
{
    public const int SlotCount = 54;
    public const int SlotSize = 0x258;
    public const int EmptySlotMarker = 0xFF;
    public const int ExpectedLength = SlotCount * SlotSize;

    private PersistentRosterSnapshot(IReadOnlyList<RosterSlot> slots)
    {
        Slots = slots;
    }

    public IReadOnlyList<RosterSlot> Slots { get; }

    public static PersistentRosterSnapshot Parse(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length != ExpectedLength)
        {
            throw new ArgumentException(
                $"Roster snapshot must contain exactly {ExpectedLength} bytes.",
                nameof(bytes));
        }

        var slots = new RosterSlot[SlotCount];
        for (var index = 0; index < SlotCount; index++)
        {
            var offset = index * SlotSize;
            slots[index] = new RosterSlot(
                index,
                bytes[offset],
                bytes[offset + 1] != EmptySlotMarker);
        }

        return new PersistentRosterSnapshot(Array.AsReadOnly(slots));
    }
}
