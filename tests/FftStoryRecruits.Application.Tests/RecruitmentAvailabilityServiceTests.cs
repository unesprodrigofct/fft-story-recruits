using FftStoryRecruits.Application.UseCases;
using FftStoryRecruits.Core.Domain;
using FftStoryRecruits.Core.Ports;
using Xunit;

namespace FftStoryRecruits.Application.Tests;

public sealed class RecruitmentAvailabilityServiceTests
{
    [Fact]
    public void AvailabilityUsesCurrentRosterSnapshot()
    {
        var rosterReader = new InMemoryRosterReader(
            new Dictionary<StoryCharacter, RosterMembership>
            {
                [StoryCharacter.Ovelia] = RosterMembership.NotRecruited,
                [StoryCharacter.Delita] = RosterMembership.Recruited
            });
        var service = new RecruitmentAvailabilityService(rosterReader, new RecruitmentGate());

        var result = service.Check(StoryCharacter.Ovelia);

        Assert.Equal(RecruitmentAvailability.Available, result);
        Assert.Equal(1, rosterReader.ReadCount);
    }

    private sealed class InMemoryRosterReader(
        IReadOnlyDictionary<StoryCharacter, RosterMembership> memberships) : IRecruitmentRosterReader
    {
        public int ReadCount { get; private set; }

        public IReadOnlyDictionary<StoryCharacter, RosterMembership> ReadMemberships()
        {
            ReadCount++;
            return memberships;
        }
    }
}
