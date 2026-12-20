namespace FftStoryRecruits.Core.Domain;

public sealed record RecruitmentBattlePlan(
    IReadOnlyList<BattleCharacter> PlayerControlledCharacters,
    BattleCharacter GuestCharacter,
    BattleEnemyFaction EnemyFaction,
    int RequiredEnemyDefeats,
    bool GuestMustSurvive,
    bool AllowsPlayerPartySelection);
