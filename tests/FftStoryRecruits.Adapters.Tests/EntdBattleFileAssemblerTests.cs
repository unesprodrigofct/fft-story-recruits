using FftStoryRecruits.Adapters.ModStudio;
using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class EntdBattleFileAssemblerTests
{
    [Fact]
    public void CreatesSixteenUnitFileAndKeepsEmptySlotsEmpty()
    {
        var slots = new byte[]?[EntdBattleFileAssembler.UnitCount];
        slots[0] = new byte[EntdUnitEncoder.UnitSize];
        slots[0]![0] = 1;
        slots[1] = Enumerable.Repeat((byte)0xFF, EntdUnitEncoder.UnitSize).ToArray();
        slots[2] = new byte[EntdUnitEncoder.UnitSize];
        slots[2]![0] = 1;
        var deployments = new Dictionary<int, BattleUnitDeployment>
        {
            [1] = new(BattleCharacter.Ramza, BattleTeam.Blue, HasControl: true),
            [2] = new(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false),
            [3] = new(BattleCharacter.Delita, BattleTeam.Red, HasControl: false)
        };

        var battle = EntdBattleFileAssembler.Assemble(slots, deployments);

        Assert.Equal(EntdBattleFileAssembler.UnitCount * EntdUnitEncoder.UnitSize, battle.Length);
        Assert.Equal((byte)0x08, battle[24]);
        Assert.Equal((byte)0xC7, battle[EntdUnitEncoder.UnitSize + 24]);
        Assert.Equal((byte)0x10, battle[2 * EntdUnitEncoder.UnitSize + 24]);
        Assert.All(
            battle.Skip(3 * EntdUnitEncoder.UnitSize),
            value => Assert.Equal((byte)0, value));
    }

    [Fact]
    public void RejectsUnitListWithOtherThanSixteenSlots()
    {
        Assert.Throws<ArgumentException>(() => EntdBattleFileAssembler.Assemble(
            new byte[]?[EntdBattleFileAssembler.UnitCount - 1],
            new Dictionary<int, BattleUnitDeployment>()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    public void RejectsDeploymentOutsideOneBasedUnitRange(int slot)
    {
        var slots = new byte[]?[EntdBattleFileAssembler.UnitCount];
        slots[0] = new byte[EntdUnitEncoder.UnitSize];
        var deployments = new Dictionary<int, BattleUnitDeployment>
        {
            [slot] = new(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false)
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EntdBattleFileAssembler.Assemble(slots, deployments));
    }

    [Fact]
    public void RejectsDeploymentForEmptySlot()
    {
        var deployments = new Dictionary<int, BattleUnitDeployment>
        {
            [1] = new(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false)
        };

        Assert.Throws<ArgumentException>(() => EntdBattleFileAssembler.Assemble(
            new byte[]?[EntdBattleFileAssembler.UnitCount],
            deployments));
    }

    [Fact]
    public void RejectsDeploymentForZeroSpriteUnitSlot()
    {
        var slots = new byte[]?[EntdBattleFileAssembler.UnitCount];
        slots[0] = new byte[EntdUnitEncoder.UnitSize];
        var deployments = new Dictionary<int, BattleUnitDeployment>
        {
            [1] = new(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false)
        };

        Assert.Throws<ArgumentException>(() => EntdBattleFileAssembler.Assemble(slots, deployments));
    }
}
