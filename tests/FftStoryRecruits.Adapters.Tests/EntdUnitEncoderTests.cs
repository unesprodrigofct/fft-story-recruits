using FftStoryRecruits.Adapters.ModStudio;
using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class EntdUnitEncoderTests
{
    [Fact]
    public void BlueGuestWithoutControlPreservesEveryUnrelatedUnitBit()
    {
        var source = Enumerable.Range(0, EntdUnitEncoder.UnitSize)
            .Select(index => (byte)(index * 7))
            .ToArray();
        source[24] = 0xFF;
        var original = source.ToArray();

        var encoded = EntdUnitEncoder.ApplyDeployment(
            source,
            new BattleUnitDeployment(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false));

        Assert.Equal(EntdUnitEncoder.UnitSize, encoded.Length);
        Assert.Equal((byte)0xC7, encoded[24]);
        for (var index = 0; index < encoded.Length; index++)
        {
            if (index != 24)
            {
                Assert.Equal(original[index], encoded[index]);
            }
        }
        Assert.Equal((byte)0xFF, source[24]);
    }

    [Fact]
    public void RedControlledUnitSetsOnlyTeamAndControlBits()
    {
        var source = new byte[EntdUnitEncoder.UnitSize];
        source[24] = 0xC7;

        var encoded = EntdUnitEncoder.ApplyDeployment(
            source,
            new BattleUnitDeployment(BattleCharacter.Ramza, BattleTeam.Red, HasControl: true));

        Assert.Equal((byte)0xDF, encoded[24]);
    }

    [Fact]
    public void RejectsUnitSlotWithIncorrectLength()
    {
        Assert.Throws<ArgumentException>(() => EntdUnitEncoder.ApplyDeployment(
            new byte[EntdUnitEncoder.UnitSize - 1],
            new BattleUnitDeployment(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false)));
    }

    [Theory]
    [InlineData(false, 0xA0)]
    [InlineData(true, 0xB0)]
    public void EncodesJoinAfterEventFlagWithoutChangingOtherByteOneFlags(bool joinAfterEvent, int expectedFlags)
    {
        var definition = new EntdUnitDefinition(
            UnitId: 40,
            SpriteSet: 40,
            MainJob: 40,
            Level: 28,
            X: 4,
            Y: 10,
            Facing: 2,
            Palette: 4,
            Team: BattleTeam.Blue,
            HasControl: false,
            AlwaysPresent: true,
            IsMonster: true,
            IsMale: true,
            IsFemale: false)
        {
            JoinAfterEvent = joinAfterEvent
        };

        var encoded = EntdUnitEncoder.CreateUnit(definition);

        Assert.Equal((byte)expectedFlags, encoded[1]);
    }

    [Fact]
    public void EncodesLoadAndSaveFormationFlagsWithoutChangingGender()
    {
        var definition = new EntdUnitDefinition(
            UnitId: 131,
            SpriteSet: 129,
            MainJob: 17,
            Level: 0xFE,
            X: 3,
            Y: 8,
            Facing: 3,
            Palette: 3,
            Team: BattleTeam.Blue,
            HasControl: true,
            AlwaysPresent: true,
            IsMonster: false,
            IsMale: false,
            IsFemale: true)
        {
            LoadFormation = true,
            SaveFormation = true
        };

        var encoded = EntdUnitEncoder.CreateUnit(definition);

        Assert.Equal((byte)0x49, encoded[1]);
    }

    [Fact]
    public void EncodesExplicitPrimaryCommandForNamedGuestSkillset()
    {
        var definition = new EntdUnitDefinition(
            UnitId: 40,
            SpriteSet: 32,
            MainJob: 32,
            Level: 28,
            X: 7,
            Y: 9,
            Facing: 3,
            Palette: 4,
            Team: BattleTeam.Blue,
            HasControl: false,
            AlwaysPresent: true,
            IsMonster: false,
            IsMale: true,
            IsFemale: false)
        {
            PrimaryCommand = 34
        };

        var encoded = EntdUnitEncoder.CreateUnit(definition);

        Assert.Equal((byte)34, encoded[29]);
    }

    [Fact]
    public void EncodesCareerJobAndLevelFields()
    {
        var definition = new EntdUnitDefinition(
            UnitId: 131,
            SpriteSet: 129,
            MainJob: 159,
            Level: 0xFE,
            X: 5,
            Y: 4,
            Facing: 1,
            Palette: 3,
            Team: BattleTeam.Red,
            HasControl: false,
            AlwaysPresent: true,
            IsMonster: false,
            IsMale: false,
            IsFemale: true)
        {
            PrerequisiteJob = 2,
            PrerequisiteJobLevel = 4
        };

        var encoded = EntdUnitEncoder.CreateUnit(definition);

        Assert.Equal((byte)0xFE, encoded[3]);
        Assert.Equal((byte)2, encoded[8]);
        Assert.Equal((byte)4, encoded[9]);
    }
}
