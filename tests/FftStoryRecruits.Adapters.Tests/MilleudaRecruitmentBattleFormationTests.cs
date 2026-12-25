using FftStoryRecruits.Adapters.ModStudio;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class MilleudaRecruitmentBattleFormationTests
{
    private const byte TestAllocatedDeathKnightJobId = 142;

    [Fact]
    public void CreatesMilleudaBossAndExactSixSoldierJobComposition()
    {
        var battle = MilleudaRecruitmentBattleFormation.Create(TestAllocatedDeathKnightJobId);

        Assert.Equal(EntdBattleFileAssembler.UnitCount * EntdUnitEncoder.UnitSize, battle.Length);

        AssertUnit(battle, 1, unitId: 131, spriteSet: 129, mainJob: TestAllocatedDeathKnightJobId, team: 1);

        var soldierJobs = Enumerable.Range(2, 6)
            .Select(slot => ReadByte(battle, slot, offset: 10))
            .ToArray();
        Assert.Equal(new byte[] { 76, 76, 76, 80, 80, 83 }, soldierJobs);

        byte[] soldierCareerJobs = [2, 2, 2, 6, 6, 9];
        for (var slot = 2; slot <= 7; slot++)
        {
            AssertUnit(battle, slot, team: 1);
            Assert.Equal((byte)0xFE, ReadByte(battle, slot, offset: 3));
            Assert.Equal(soldierCareerJobs[slot - 2], ReadByte(battle, slot, offset: 8));
            Assert.Equal((byte)6, ReadByte(battle, slot, offset: 9));
            Assert.Equal((byte)0xFE, ReadByte(battle, slot, offset: 11));
        }

        var occupiedIds = Enumerable.Range(0, EntdBattleFileAssembler.UnitCount)
            .Select(index => battle[index * EntdUnitEncoder.UnitSize + 32])
            .Where(unitId => unitId != 0)
            .ToArray();
        Assert.Equal(7, occupiedIds.Length);
        Assert.Equal(occupiedIds.Length, occupiedIds.Distinct().Count());
        Assert.All(battle[(7 * EntdUnitEncoder.UnitSize)..], value => Assert.Equal((byte)0, value));
    }

    [Fact]
    public void PlacesEveryAuthoredUnitOnValidLenalianPlateauTiles()
    {
        var battle = MilleudaRecruitmentBattleFormation.Create(TestAllocatedDeathKnightJobId);

        var positions = Enumerable.Range(1, 7)
            .Select(slot => (
                X: ReadByte(battle, slot, offset: 25),
                Y: ReadByte(battle, slot, offset: 26)))
            .ToArray();

        for (var slot = 1; slot <= 7; slot++)
        {
            var x = ReadByte(battle, slot, offset: 25);
            var y = ReadByte(battle, slot, offset: 26);

            Assert.InRange(x, (byte)0, (byte)10);
            Assert.InRange(y, (byte)0, (byte)10);
            Assert.False(x == 9 && y == 1);
        }

        for (var first = 0; first < positions.Length; first++)
        {
            for (var second = first + 1; second < positions.Length; second++)
            {
                var distance = Math.Max(
                    Math.Abs(positions[first].X - positions[second].X),
                    Math.Abs(positions[first].Y - positions[second].Y));
                Assert.True(distance >= 2, $"Units {first + 1} and {second + 1} are adjacent.");
            }
        }

        Assert.Equal((byte)7, ReadByte(battle, 1, offset: 25));
        Assert.Equal((byte)3, ReadByte(battle, 1, offset: 26));
        Assert.Equal((byte)3, ReadByte(battle, 1, offset: 23));
        Assert.Equal(new byte[] { 5, 7, 9, 9, 7, 5 }, Enumerable.Range(2, 6)
            .Select(slot => ReadByte(battle, slot, offset: 25)).ToArray());
        Assert.Equal(new byte[] { 1, 1, 3, 5, 5, 5 }, Enumerable.Range(2, 6)
            .Select(slot => ReadByte(battle, slot, offset: 26)).ToArray());
    }

    [Fact]
    public void SupportsWotlDeathKnightJob165()
    {
        var battle = MilleudaRecruitmentBattleFormation.Create(165);

        Assert.Equal((byte)165, battle[10]);
    }

    [Fact]
    public void SupportsFrameworkAllocatedFollowupTestJob174()
    {
        var battle = MilleudaRecruitmentBattleFormation.Create(174);

        Assert.Equal((byte)174, battle[10]);
    }

    [Fact]
    public void KeepsTheMilleudaOutcomeSlotAuthoredAndNotFormationLoaded()
    {
        var battle = MilleudaRecruitmentBattleFormation.Create(TestAllocatedDeathKnightJobId);

        Assert.Equal((byte)131, ReadByte(battle, 1, offset: 32));
        Assert.Equal((byte)75, ReadByte(battle, 1, offset: 2));
        Assert.Equal((byte)0, (byte)(ReadByte(battle, 1, offset: 1) & 0x08));
    }

    [Theory]
    [InlineData(17)]
    [InlineData(76)]
    [InlineData(144)]
    public void RejectsVanillaOrUnallocatedJobIds(byte jobId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MilleudaRecruitmentBattleFormation.Create(jobId));
    }

    private static void AssertUnit(byte[] battle, int oneBasedSlot, byte? unitId = null, byte? spriteSet = null, byte? mainJob = null, byte? team = null)
    {
        if (unitId is not null)
        {
            Assert.Equal(unitId, ReadByte(battle, oneBasedSlot, offset: 32));
        }

        if (spriteSet is not null)
        {
            Assert.Equal(spriteSet, ReadByte(battle, oneBasedSlot, offset: 0));
        }

        if (mainJob is not null)
        {
            Assert.Equal(mainJob, ReadByte(battle, oneBasedSlot, offset: 10));
        }

        if (team is not null)
        {
            Assert.Equal(team, (byte)((ReadByte(battle, oneBasedSlot, offset: 24) & 0x30) >> 4));
        }
    }

    private static byte ReadByte(byte[] battle, int oneBasedSlot, int offset)
        => battle[((oneBasedSlot - 1) * EntdUnitEncoder.UnitSize) + offset];
}
