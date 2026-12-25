namespace FftStoryRecruits.Core.Domain;

public sealed class RecruitmentGate
{
    public RecruitmentAvailability Evaluate(
        StoryCharacter character,
        IReadOnlyDictionary<StoryCharacter, RosterMembership> roster)
    {
        ArgumentNullException.ThrowIfNull(roster);

        if (!Enum.IsDefined(character))
        {
            return RecruitmentAvailability.RosterStateUnknown;
        }

        if (!roster.TryGetValue(character, out var membership) || !Enum.IsDefined(membership))
        {
            return RecruitmentAvailability.RosterStateUnknown;
        }

        if (membership == RosterMembership.Recruited)
        {
            return RecruitmentAvailability.AlreadyRecruited;
        }

        if (membership is RosterMembership.Unknown or RosterMembership.Ambiguous)
        {
            return RecruitmentAvailability.RosterStateUnknown;
        }

        var prerequisite = RequiredPrerequisite(character);
        if (prerequisite is null)
        {
            return RecruitmentAvailability.Available;
        }

        if (!roster.TryGetValue(prerequisite.Value, out var prerequisiteMembership)
            || !Enum.IsDefined(prerequisiteMembership)
            || prerequisiteMembership is RosterMembership.Unknown or RosterMembership.Ambiguous)
        {
            return RecruitmentAvailability.RosterStateUnknown;
        }

        return prerequisiteMembership == RosterMembership.Recruited
            ? RecruitmentAvailability.Available
            : RecruitmentAvailability.PrerequisiteNotRecruited;
    }

    private static StoryCharacter? RequiredPrerequisite(StoryCharacter character)
        => character switch
        {
            StoryCharacter.Wiegraf => StoryCharacter.Milleuda,
            StoryCharacter.Ovelia => StoryCharacter.Delita,
            StoryCharacter.Delita or StoryCharacter.Milleuda => null,
            _ => null
        };
}
