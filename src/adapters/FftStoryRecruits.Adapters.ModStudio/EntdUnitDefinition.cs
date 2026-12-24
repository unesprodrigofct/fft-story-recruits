using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public sealed record EntdUnitDefinition(
    byte UnitId,
    byte SpriteSet,
    byte MainJob,
    byte Level,
    byte X,
    byte Y,
    byte Facing,
    byte Palette,
    BattleTeam Team,
    bool HasControl,
    bool AlwaysPresent,
    bool IsMonster,
    bool IsMale,
    bool IsFemale)
{
    public byte UnitName { get; init; } = byte.MaxValue;

    public bool JoinAfterEvent { get; init; }

    public bool LoadFormation { get; init; }

    public bool SaveFormation { get; init; }

    public byte PrimaryCommand { get; init; } = byte.MaxValue;

    public byte SecondaryCommand { get; init; }

    public byte PrerequisiteJob { get; init; }

    public byte PrerequisiteJobLevel { get; init; }
}
