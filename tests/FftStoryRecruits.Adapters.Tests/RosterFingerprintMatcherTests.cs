using FftStoryRecruits.Adapters.Memory;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class RosterFingerprintMatcherTests
{
    private const int SlotSize = 0x258;
    private const int SlotCount = 54;

    [Fact]
    public void ReturnsUniqueMatchForOccupiedRosterSlot()
    {
        var roster = EmptyRoster();
        WriteRosterFingerprint(roster, slot: 7, new UnitFingerprint(0xA0, 2, 19, 0x1234));

        var result = RosterFingerprintMatcher.Find(roster, new UnitFingerprint(0xA0, 2, 19, 0x1234));

        Assert.Equal(FingerprintMatchStatus.Unique, result.Status);
        Assert.Equal(new[] { 7 }, result.SlotIndices);
    }

    [Fact]
    public void ReportsAmbiguousWhenMoreThanOneOccupiedSlotHasFingerprint()
    {
        var roster = EmptyRoster();
        var fingerprint = new UnitFingerprint(0x80, 1, 4, 0x0456);
        WriteRosterFingerprint(roster, slot: 3, fingerprint);
        WriteRosterFingerprint(roster, slot: 12, fingerprint);

        var result = RosterFingerprintMatcher.Find(roster, fingerprint);

        Assert.Equal(FingerprintMatchStatus.Ambiguous, result.Status);
        Assert.Equal(new[] { 3, 12 }, result.SlotIndices);
    }

    [Fact]
    public void DoesNotMatchEmptySlotEvenWhenItsBytesMatchFingerprint()
    {
        var roster = EmptyRoster();
        WriteRosterFingerprint(roster, slot: 2, new UnitFingerprint(0, 0, 0, 0), occupied: false);

        var result = RosterFingerprintMatcher.Find(roster, new UnitFingerprint(0, 0, 0, 0));

        Assert.Equal(FingerprintMatchStatus.NotFound, result.Status);
        Assert.Empty(result.SlotIndices);
    }

    private static byte[] EmptyRoster()
    {
        var roster = new byte[SlotCount * SlotSize];
        for (var slot = 0; slot < SlotCount; slot++)
        {
            roster[slot * SlotSize + 1] = 0xFF;
        }

        return roster;
    }

    private static void WriteRosterFingerprint(
        byte[] roster,
        int slot,
        UnitFingerprint fingerprint,
        bool occupied = true)
    {
        var offset = slot * SlotSize;
        roster[offset + 1] = occupied ? (byte)0 : (byte)0xFF;
        roster[offset + 4] = fingerprint.SexBits;
        roster[offset + 5] = fingerprint.BirthdayFirst;
        roster[offset + 6] = fingerprint.BirthdaySecond;
        roster[offset + 0x230] = (byte)fingerprint.NameNumber;
        roster[offset + 0x231] = (byte)(fingerprint.NameNumber >> 8);
    }
}
