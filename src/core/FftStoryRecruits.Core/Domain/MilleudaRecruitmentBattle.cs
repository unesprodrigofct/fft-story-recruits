namespace FftStoryRecruits.Core.Domain;

public static class MilleudaRecruitmentBattle
{
    public static RecruitmentBattlePlan Create()
        => new(
            Array.AsReadOnly(new[] { BattleCharacter.Ramza }),
            GuestDeployment: null,
            EnemyFaction: BattleEnemyFaction.HumanSoldiers,
            VictoryCondition: RecruitmentVictoryCondition.DefeatCharacter(StoryCharacter.Milleuda),
            GuestMustSurvive: false,
            AllowsPlayerPartySelection: false);
}
