using FftStoryRecruits.Adapters.Memory;
using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class SnapshotRecruitmentRosterReaderTests
{
    private const int SlotSize = 0x258;
    private const int SlotCount = 54;

    [Fact]
    public void ReportsUnmappedCharacterAsUnknown()
    {
        var reader = Reader(EmptyRoster(), new Dictionary<StoryCharacter, IReadOnlyCollection<byte>>());

        var memberships = reader.ReadMemberships();

        Assert.Equal(RosterMembership.Unknown, memberships[StoryCharacter.Delita]);
    }

    [Fact]
    public void ReportsMappedCharacterAbsentFromPersistentRosterAsNotRecruited()
    {
        var identities = new Dictionary<StoryCharacter, IReadOnlyCollection<byte>>
        {
            [StoryCharacter.Delita] = new byte[] { 4, 5, 6 }
        };
        var reader = Reader(EmptyRoster(), identities);

        var memberships = reader.ReadMemberships();

        Assert.Equal(RosterMembership.NotRecruited, memberships[StoryCharacter.Delita]);
    }

    [Fact]
    public void ReportsPresentIdentityAsAmbiguousRatherThanRecruited()
    {
        var roster = EmptyRoster();
        roster[0] = 5;
        roster[1] = 0;
        var identities = new Dictionary<StoryCharacter, IReadOnlyCollection<byte>>
        {
            [StoryCharacter.Delita] = new byte[] { 4, 5, 6 }
        };
        var reader = Reader(roster, identities);

        var memberships = reader.ReadMemberships();

        Assert.Equal(RosterMembership.Ambiguous, memberships[StoryCharacter.Delita]);
    }

    private static SnapshotRecruitmentRosterReader Reader(
        byte[] roster,
        IReadOnlyDictionary<StoryCharacter, IReadOnlyCollection<byte>> identities)
        => new(() => roster, identities);

    private static byte[] EmptyRoster()
    {
        var roster = new byte[SlotCount * SlotSize];
        for (var slot = 0; slot < SlotCount; slot++)
        {
            roster[slot * SlotSize + 1] = 0xFF;
        }

        return roster;
    }
}
