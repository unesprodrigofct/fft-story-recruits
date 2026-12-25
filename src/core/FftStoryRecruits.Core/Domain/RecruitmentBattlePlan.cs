namespace FftStoryRecruits.Core.Domain;

public sealed record RecruitmentBattlePlan(
    IReadOnlyList<BattleCharacter> PlayerControlledCharacters,
    BattleUnitDeployment? GuestDeployment,
    BattleEnemyFaction EnemyFaction,
    RecruitmentVictoryCondition VictoryCondition,
    bool GuestMustSurvive,
    bool AllowsPlayerPartySelection)
{
    public BattleCharacter? GuestCharacter => GuestDeployment?.Character;
}
