using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class PersistentRosterSnapshotTests
{
    [Fact]
    public void ParsesAllSlotsAndUsesSecondByteToIdentifyEmptySlots()
    {
        var bytes = new byte[PersistentRosterSnapshot.ExpectedLength];
        bytes[0] = 42;
        bytes[1] = 0;

        var emptySlot = PersistentRosterSnapshot.SlotSize;
        bytes[emptySlot] = 7;
        bytes[emptySlot + 1] = PersistentRosterSnapshot.EmptySlotMarker;

        var snapshot = PersistentRosterSnapshot.Parse(bytes);

        Assert.Equal(PersistentRosterSnapshot.SlotCount, snapshot.Slots.Count);
        Assert.True(snapshot.Slots[0].IsOccupied);
        Assert.Equal((byte)42, snapshot.Slots[0].Identity);
        Assert.False(snapshot.Slots[1].IsOccupied);
    }

    [Fact]
    public void RejectsSnapshotWithUnexpectedLength()
    {
        var bytes = new byte[PersistentRosterSnapshot.ExpectedLength - 1];

        Assert.Throws<ArgumentException>(() => PersistentRosterSnapshot.Parse(bytes));
    }
}
