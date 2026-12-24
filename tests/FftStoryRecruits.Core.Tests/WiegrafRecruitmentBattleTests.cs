using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class WiegrafRecruitmentBattleTests
{
    [Fact]
    public void BattleHasFixedPlayerPartyAndWiegrafAsGuest()
    {
        var plan = WiegrafRecruitmentBattle.Create();

        Assert.Equal(
            new[] { BattleCharacter.Ramza, BattleCharacter.Milleuda },
            plan.PlayerControlledCharacters);
        Assert.Equal(BattleCharacter.Wiegraf, plan.GuestCharacter);
        Assert.NotNull(plan.GuestDeployment);
        Assert.Equal(BattleTeam.Blue, plan.GuestDeployment!.Team);
        Assert.False(plan.GuestDeployment.HasControl);
        Assert.DoesNotContain(BattleCharacter.Wiegraf, plan.PlayerControlledCharacters);
        Assert.Equal(BattleEnemyFaction.Demons, plan.EnemyFaction);
        Assert.Equal(RecruitmentVictoryCondition.DefeatEnemyCount(5), plan.VictoryCondition);
        Assert.True(plan.GuestMustSurvive);
        Assert.False(plan.AllowsPlayerPartySelection);
    }
}
