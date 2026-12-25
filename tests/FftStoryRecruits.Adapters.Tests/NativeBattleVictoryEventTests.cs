using FftStoryRecruits.Adapters.ModStudio;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class NativeBattleVictoryEventTests
{
    [Fact]
    public void PreservesExecutableInstructionsButNotPadding()
    {
        var source = CreateSyntheticScript();
        var nativeEvent = NativeBattleVictoryEvent.FromEvent94(
            [.. source, 0xF2, 0xF2],
            music1: 12,
            music2: 34);

        Assert.Equal(source, nativeEvent.CopyScript());
        Assert.Equal((byte)12, nativeEvent.Music1);
        Assert.Equal((byte)34, nativeEvent.Music2);
    }

    [Fact]
    public void OwnsItsScriptIndependentlyOfCallerBuffers()
    {
        var source = CreateSyntheticScript();
        var expected = (byte[])source.Clone();
        var nativeEvent = NativeBattleVictoryEvent.FromEvent94(source, 12, 0);
        source[0] = 0xDB;
        var returned = nativeEvent.CopyScript();
        returned[0] = 0xDB;

        Assert.Equal(expected, nativeEvent.CopyScript());
    }

    [Fact]
    public void DoesNotTreatAnOperandByteAsTheTerminator()
    {
        var source = CreateSyntheticScript();
        source[1] = 0xDB; // The low byte of the initial wait's frame count.

        var nativeEvent = NativeBattleVictoryEvent.FromEvent94(source, 12, 0);

        Assert.Equal(source, nativeEvent.CopyScript());
    }

    [Theory]
    [MemberData(nameof(IncompleteScripts))]
    public void RejectsIncompleteOrUnsupportedVictoryMaterial(byte[] source)
    {
        Assert.Throws<ArgumentException>(
            () => NativeBattleVictoryEvent.FromEvent94(source, 12, 0));
    }

    public static TheoryData<byte[]> IncompleteScripts()
    {
        var complete = CreateSyntheticScript();
        var missingResult = complete.ToList();
        missingResult.RemoveRange(9, 6); // Omit result 3 and its wait.
        var wrongOrder = (byte[])complete.Clone();
        wrongOrder[4] = 3; // Results must begin with 2, not 3.
        var duplicateResult = (byte[])complete.Clone();
        duplicateResult[10] = 2;
        var wrongWait = (byte[])complete.Clone();
        wrongWait[7] = 4; // Camera task instead of conditions task.
        var noWait = complete.ToList();
        noWait.RemoveRange(6, 3);
        var afterEnd = new byte[] { 0xDB }.Concat(complete).ToArray();

        return
        [
            Array.Empty<byte>(),
            new byte[] { 0xB0, 0, 0, 1, 0, 0xDB },
            missingResult.ToArray(),
            wrongOrder,
            duplicateResult,
            wrongWait,
            noWait.ToArray(),
            new byte[] { 0xF1, 1 },
            new byte[] { 0xFF, 0xDB },
            complete[..^1],
            afterEnd
        ];
    }

    // Hand-authored protocol fixture, not an extracted game script.
    private static byte[] CreateSyntheticScript()
        =>
        [
            0xF1, 7, 0,
            0x78, 2, 9, 0xE5, 56, 0,
            0x78, 3, 9, 0xE5, 56, 0,
            0x78, 4, 9, 0xE5, 56, 0,
            0x78, 5, 9, 0xE5, 56, 0,
            0x78, 6, 9, 0xE5, 56, 0,
            0x78, 7, 9, 0xE5, 56, 0,
            0xDB
        ];
}
