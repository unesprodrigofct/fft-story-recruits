using System.Buffers.Binary;

namespace FftStoryRecruits.Adapters.Memory;

public static class UnitFingerprintParser
{
    private const byte SexMask = 0xE0;
    private const int RosterMinimumLength = 0x232;
    private const int BattleMinimumLength = 0x1FE;

    public static UnitFingerprint FromRosterUnit(ReadOnlySpan<byte> unit)
    {
        if (unit.Length < RosterMinimumLength)
        {
            throw new ArgumentException(
                $"Roster unit must contain at least {RosterMinimumLength} bytes.",
                nameof(unit));
        }

        return new UnitFingerprint(
            (byte)(unit[0x04] & SexMask),
            unit[0x05],
            unit[0x06],
            BinaryPrimitives.ReadUInt16LittleEndian(unit.Slice(0x230, sizeof(ushort))));
    }

    public static UnitFingerprint FromBattleUnit(ReadOnlySpan<byte> unit)
    {
        if (unit.Length < BattleMinimumLength)
        {
            throw new ArgumentException(
                $"Battle unit must contain at least {BattleMinimumLength} bytes.",
                nameof(unit));
        }

        return new UnitFingerprint(
            (byte)(unit[0x06] & SexMask),
            unit[0x08],
            unit[0x09],
            BinaryPrimitives.ReadUInt16LittleEndian(unit.Slice(0x1FC, sizeof(ushort))));
    }
}
