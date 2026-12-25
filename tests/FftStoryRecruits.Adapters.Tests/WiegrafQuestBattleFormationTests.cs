using System.Reflection;
using FftStoryRecruits.Adapters.ModStudio;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class WiegrafQuestBattleFormationTests
{
    private const byte TestAllocatedDeathKnightJobId = 142;

    [Fact]
    public void Creates640ByteFormationWithExpectedRosterAndFactions()
    {
        var battle = WiegrafQuestBattleFormation.Create(TestAllocatedDeathKnightJobId);

        Assert.Equal(EntdBattleFileAssembler.UnitCount * EntdUnitEncoder.UnitSize, battle.Length);
        AssertUnit(battle, 1, unitId: 3, spriteSet: 3, mainJob: 3, level: 0xFE, x: 3, y: 11, facing: 3, team: 0, hasControl: true, characterFlags: 0x80);
        AssertUnit(battle, 2, unitId: 131, spriteSet: 129, mainJob: TestAllocatedDeathKnightJobId, level: 0xFE, x: 3, y: 8, facing: 3, team: 0, hasControl: true, characterFlags: 0x49);
        AssertUnit(battle, 3, unitId: 40, spriteSet: 32, mainJob: 32, level: 28, x: 7, y: 9, facing: 3, team: 0, hasControl: false, characterFlags: 0x90);

        var enemyIds = new byte[] { 128, 129, 132, 133 };
        var enemyXs = new byte[] { 10, 11, 10, 11 };
        var enemyYs = new byte[] { 3, 6, 10, 13 };
        for (var index = 0; index < enemyIds.Length; index++)
        {
            AssertUnit(
                battle,
                oneBasedSlot: index + 4,
                unitId: enemyIds[index],
                spriteSet: 130,
                mainJob: 153,
                level: new byte[] { 28, 29, 27, 28 }[index],
                x: enemyXs[index],
                y: enemyYs[index],
                facing: 1,
                team: 1,
                hasControl: false,
                characterFlags: 0x20);
        }

        var occupiedIds = Enumerable.Range(0, EntdBattleFileAssembler.UnitCount)
            .Select(index => battle[index * EntdUnitEncoder.UnitSize + 32])
            .Where(unitId => unitId != 0)
            .ToArray();
        Assert.Equal(7, occupiedIds.Length);
        Assert.Equal(occupiedIds.Length, occupiedIds.Distinct().Count());

        Assert.All(
            battle[(8 * EntdUnitEncoder.UnitSize)..],
            value => Assert.Equal((byte)0, value));
    }

    [Fact]
    public void SupportsWotlDeathKnightJob165()
    {
        var battle = WiegrafQuestBattleFormation.Create(165);

        Assert.Equal((byte)165, battle[EntdUnitEncoder.UnitSize + 10]);
    }

    [Fact]
    public void MarksOnlyProtectedWiegrafAsJoiningAfterEvent()
    {
        var battle = WiegrafQuestBattleFormation.Create(TestAllocatedDeathKnightJobId);

        for (var slot = 1; slot <= 8; slot++)
        {
            var unitOffset = (slot - 1) * EntdUnitEncoder.UnitSize;
            var joinAfterEvent = (battle[unitOffset + 1] & 0x10) != 0;

            Assert.Equal(slot == 3, joinAfterEvent);
            Assert.Equal(slot == 2, (battle[unitOffset + 1] & 0x08) != 0);
            Assert.Equal(slot == 2, (battle[unitOffset + 1] & 0x01) != 0);
        }

        var protectedUnitOffset = 2 * EntdUnitEncoder.UnitSize;
        Assert.Equal((byte)0x90, battle[protectedUnitOffset + 1]);
        Assert.Equal((byte)0x80, battle[protectedUnitOffset + 24]);
        Assert.Equal((byte)34, battle[protectedUnitOffset + 29]);
    }

    [Fact]
    public void UsesRecruitedMilleudaAndSpreadsBothTeamsFacingEachOther()
    {
        var battle = WiegrafQuestBattleFormation.Create(TestAllocatedDeathKnightJobId);

        AssertUnit(battle, 2, unitId: 131, spriteSet: 129, mainJob: TestAllocatedDeathKnightJobId, level: 0xFE, x: 3, y: 8, facing: 3, team: 0, hasControl: true, characterFlags: 0x49);
        AssertUnit(battle, 3, unitId: 40, spriteSet: 32, mainJob: 32, level: 28, x: 7, y: 9, facing: 3, team: 0, hasControl: false, characterFlags: 0x90);

        Assert.Equal((byte)4, ReadByte(battle, oneBasedSlot: 2, offset: 23));
        Assert.Equal((byte)34, ReadByte(battle, oneBasedSlot: 3, offset: 29));
        Assert.Equal((byte)0, ReadByte(battle, oneBasedSlot: 8, offset: 32));

        var demonPositions = Enumerable.Range(4, 4)
            .Select(slot => (X: ReadByte(battle, slot, offset: 25), Y: ReadByte(battle, slot, offset: 26)))
            .ToArray();
        Assert.Equal(4, demonPositions.Distinct().Count());
        Assert.All(Enumerable.Range(4, 4), slot => Assert.Equal((byte)1, ReadByte(battle, slot, offset: 27)));

        var wiegrafX = ReadByte(battle, oneBasedSlot: 3, offset: 25);
        var wiegrafY = ReadByte(battle, oneBasedSlot: 3, offset: 26);
        var nearestDemonDistance = demonPositions.Min(
            position => Math.Abs(position.X - wiegrafX) + Math.Abs(position.Y - wiegrafY));
        Assert.InRange(nearestDemonDistance, 1, 4);

        Assert.Equal((byte)3, ReadByte(battle, oneBasedSlot: 1, offset: 27));
        Assert.Equal((byte)3, ReadByte(battle, oneBasedSlot: 2, offset: 27));
    }

    private static void AssertUnit(
        byte[] battle,
        int oneBasedSlot,
        byte unitId,
        byte spriteSet,
        byte mainJob,
        byte level,
        byte x,
        byte y,
        byte facing,
        byte team,
        bool hasControl,
        byte characterFlags)
    {
        var offset = (oneBasedSlot - 1) * EntdUnitEncoder.UnitSize;
        Assert.Equal(spriteSet, battle[offset]);
        Assert.Equal(characterFlags, battle[offset + 1]);
        Assert.Equal(level, battle[offset + 3]);
        Assert.Equal(mainJob, battle[offset + 10]);
        Assert.Equal((byte)(0x80 | (team << 4) | (hasControl ? 0x08 : 0)), battle[offset + 24]);
        Assert.Equal(x, battle[offset + 25]);
        Assert.Equal(y, battle[offset + 26]);
        Assert.Equal(facing, battle[offset + 27]);
        Assert.Equal(unitId, battle[offset + 32]);
    }

    private static byte ReadByte(byte[] battle, int oneBasedSlot, int offset)
        => battle[((oneBasedSlot - 1) * EntdUnitEncoder.UnitSize) + offset];
}
