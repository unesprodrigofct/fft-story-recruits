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
        Assert.Equal(BattleEnemyFaction.Demons, plan.EnemyFaction);
        Assert.Equal(5, plan.RequiredEnemyDefeats);
        Assert.True(plan.GuestMustSurvive);
        Assert.False(plan.AllowsPlayerPartySelection);
    }
}
