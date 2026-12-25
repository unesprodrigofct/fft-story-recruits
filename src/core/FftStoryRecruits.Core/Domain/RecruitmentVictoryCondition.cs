namespace FftStoryRecruits.Core.Domain;

public abstract record RecruitmentVictoryCondition
{
    private RecruitmentVictoryCondition()
    {
    }

    public static RecruitmentVictoryCondition DefeatEnemyCount(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "The required enemy count must be positive.");
        }

        return new EnemyCountDefeated(count);
    }

    public static RecruitmentVictoryCondition DefeatCharacter(StoryCharacter character)
    {
        if (!Enum.IsDefined(character))
        {
            throw new ArgumentOutOfRangeException(nameof(character), "The required character is not supported.");
        }

        return new CharacterDefeated(character);
    }

    private sealed record EnemyCountDefeated(int Count) : RecruitmentVictoryCondition;

    private sealed record CharacterDefeated(StoryCharacter Character) : RecruitmentVictoryCondition;
}
