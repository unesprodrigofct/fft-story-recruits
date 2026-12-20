namespace FftStoryRecruits.Core.Domain;

public static class WiegrafRecruitmentBattle
{
    public static RecruitmentBattlePlan Create()
        => new(
            Array.AsReadOnly(new[] { BattleCharacter.Ramza, BattleCharacter.Milleuda }),
            BattleCharacter.Wiegraf,
            EnemyFaction: BattleEnemyFaction.Demons,
            RequiredEnemyDefeats: 5,
            GuestMustSurvive: true,
            AllowsPlayerPartySelection: false);
}
