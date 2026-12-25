namespace FftStoryRecruits.Core.Domain;

public sealed record BattleUnitDeployment(
    BattleCharacter Character,
    BattleTeam Team,
    bool HasControl);
