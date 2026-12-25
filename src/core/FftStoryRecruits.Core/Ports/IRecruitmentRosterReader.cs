using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Core.Ports;

public interface IRecruitmentRosterReader
{
    IReadOnlyDictionary<StoryCharacter, RosterMembership> ReadMemberships();
}
