using System.Buffers.Binary;

namespace FftStoryRecruits.Adapters.ModStudio;

/// <summary>
/// A structurally checked event-094 script supplied from the caller's local game
/// data. No native game script is embedded in this assembly.
/// </summary>
public sealed class NativeBattleVictoryEvent
{
    private const int MaximumCodeBytes = 0x2800 - 4;
    private readonly byte[] script;

    private NativeBattleVictoryEvent(byte[] script, byte music1, byte music2)
    {
        this.script = script;
        Music1 = music1;
        Music2 = music2;
    }

    public byte Music1 { get; }
    public byte Music2 { get; }

    public byte[] CopyScript() => (byte[])script.Clone();

    public static NativeBattleVictoryEvent FromEvent94(
        ReadOnlySpan<byte> script,
        byte music1,
        byte music2)
    {
        var expectedDisplay = 2;
        var requiresConditionsWait = false;
        var offset = 0;

        while (offset < script.Length && offset < MaximumCodeBytes)
        {
            var opcode = script[offset];
            var operandBytes = OperandBytes(opcode);
            if (operandBytes < 0 || operandBytes > script.Length - offset - 1)
            {
                throw new ArgumentException(
                    $"Native victory script has an unsupported or truncated instruction at byte {offset}.",
                    nameof(script));
            }

            var nextOffset = offset + 1 + operandBytes;
            if (requiresConditionsWait)
            {
                if (opcode != 0xE5
                    || BinaryPrimitives.ReadUInt16LittleEndian(script.Slice(offset + 1, 2)) != 56)
                {
                    throw new ArgumentException(
                        "Each native result must immediately wait for conditions task 56.",
                        nameof(script));
                }

                requiresConditionsWait = false;
                expectedDisplay++;
            }
            else if (opcode == 0x78)
            {
                if (expectedDisplay > 7 || script[offset + 1] != expectedDisplay)
                {
                    throw new ArgumentException(
                        "Native victory results must contain displays 2 through 7 exactly once, in order.",
                        nameof(script));
                }

                requiresConditionsWait = true;
            }
            else if (opcode == 0xDB)
            {
                if (expectedDisplay != 8)
                {
                    throw new ArgumentException(
                        "Native victory script ends before all results have completed.",
                        nameof(script));
                }

                return new NativeBattleVictoryEvent(script[..nextOffset].ToArray(), music1, music2);
            }

            offset = nextOffset;
        }

        throw new ArgumentException(
            "Native victory script has no complete terminator within the Framework script limit.",
            nameof(script));
    }

    // Operand sizes of the straight-line instructions observed in event 094.
    // Reject other scripts instead of guessing their layout or branch behavior.
    private static int OperandBytes(byte opcode) => opcode switch
    {
        0xF1 or 0x60 or 0xE5 or 0x78 => 2,
        0x1C or 0x63 => 1,
        0x76 => 6,
        0x3E => 9,
        0x77 or 0x82 or 0xDB => 0,
        _ => -1
    };
}
