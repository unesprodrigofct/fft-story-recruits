using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class MilleudaRecruitmentBattleTests
{
    [Fact]
    public void RequiresDefeatingMilleudaWhileAllowingTheSixSoldiersToRemain()
    {
        var plan = MilleudaRecruitmentBattle.Create();

        Assert.Equal(new[] { BattleCharacter.Ramza }, plan.PlayerControlledCharacters);
        Assert.Null(plan.GuestDeployment);
        Assert.Equal(BattleEnemyFaction.HumanSoldiers, plan.EnemyFaction);
        Assert.Equal(
            RecruitmentVictoryCondition.DefeatCharacter(StoryCharacter.Milleuda),
            plan.VictoryCondition);
    }

    [Fact]
    public void RejectsNonPositiveEnemyDefeatCount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RecruitmentVictoryCondition.DefeatEnemyCount(0));
    }

    [Fact]
    public void RejectsUnknownCharacterVictoryTarget()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RecruitmentVictoryCondition.DefeatCharacter((StoryCharacter)int.MaxValue));
    }
}
