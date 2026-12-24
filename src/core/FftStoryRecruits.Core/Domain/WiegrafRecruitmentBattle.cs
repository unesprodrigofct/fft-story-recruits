namespace FftStoryRecruits.Core.Domain;

public static class WiegrafRecruitmentBattle
{
    public static RecruitmentBattlePlan Create()
        => new(
            Array.AsReadOnly(new[] { BattleCharacter.Ramza, BattleCharacter.Milleuda }),
            new BattleUnitDeployment(BattleCharacter.Wiegraf, BattleTeam.Blue, HasControl: false),
            EnemyFaction: BattleEnemyFaction.Demons,
            VictoryCondition: RecruitmentVictoryCondition.DefeatEnemyCount(5),
            GuestMustSurvive: true,
            AllowsPlayerPartySelection: false);
}
