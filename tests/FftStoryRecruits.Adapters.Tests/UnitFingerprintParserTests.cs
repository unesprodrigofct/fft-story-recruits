using FftStoryRecruits.Adapters.Memory;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class UnitFingerprintParserTests
{
    [Fact]
    public void CorrelatesRosterAndBattleCopiesUsingDocumentedFingerprintFields()
    {
        var rosterUnit = new byte[0x258];
        rosterUnit[0x04] = 0xE7;
        rosterUnit[0x05] = 0x03;
        rosterUnit[0x06] = 0x19;
        rosterUnit[0x230] = 0x34;
        rosterUnit[0x231] = 0x12;

        var battleUnit = new byte[0x258];
        battleUnit[0x06] = 0xE1;
        battleUnit[0x08] = 0x03;
        battleUnit[0x09] = 0x19;
        battleUnit[0x1FC] = 0x34;
        battleUnit[0x1FD] = 0x12;

        var rosterFingerprint = UnitFingerprintParser.FromRosterUnit(rosterUnit);
        var battleFingerprint = UnitFingerprintParser.FromBattleUnit(battleUnit);

        Assert.Equal(rosterFingerprint, battleFingerprint);
        Assert.Equal((ushort)0x1234, rosterFingerprint.NameNumber);
        Assert.Equal((byte)0xE0, rosterFingerprint.SexBits);
    }

    [Fact]
    public void RejectsBattleUnitTooShortForFingerprintFields()
    {
        Assert.Throws<ArgumentException>(() => UnitFingerprintParser.FromBattleUnit(new byte[0x1FD]));
    }
}
