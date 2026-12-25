namespace FftStoryRecruits.Adapters.ModStudio;

internal static class ModStudioCustomJobId
{
    private static readonly HashSet<byte> AllocatableIds =
    [
        142, 143, 146, 147, 148, 149, 155, 156, 157, 158, 159, 174
    ];

    public static void Validate(byte value, string parameterName)
    {
        if (!AllocatableIds.Contains(value))
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "The job ID must be one of Mod Studio's allocatable custom-job IDs.");
        }
    }

    public static void ValidateForBattle(byte value, string parameterName)
    {
        if (value != DeathKnightJobConfiguration.WotlDeathKnightJobId)
        {
            Validate(value, parameterName);
        }
    }
}
