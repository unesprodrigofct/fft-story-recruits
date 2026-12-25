using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class RecruitmentGateTests
{
    private readonly RecruitmentGate _gate = new();

    [Fact]
    public void OveliaIsBlockedWhenDelitaIsOnlyAGuest()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Ovelia,
            Roster(
                (StoryCharacter.Ovelia, RosterMembership.NotRecruited),
                (StoryCharacter.Delita, RosterMembership.GuestOnly)));

        Assert.Equal(RecruitmentAvailability.PrerequisiteNotRecruited, result);
    }

    [Fact]
    public void OveliaIsAvailableWhenDelitaIsRecruited()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Ovelia,
            Roster(
                (StoryCharacter.Ovelia, RosterMembership.NotRecruited),
                (StoryCharacter.Delita, RosterMembership.Recruited)));

        Assert.Equal(RecruitmentAvailability.Available, result);
    }

    [Fact]
    public void WiegrafIsBlockedUntilMilleudaIsRecruited()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Wiegraf,
            Roster(
                (StoryCharacter.Wiegraf, RosterMembership.NotRecruited),
                (StoryCharacter.Milleuda, RosterMembership.NotRecruited)));

        Assert.Equal(RecruitmentAvailability.PrerequisiteNotRecruited, result);
    }

    [Theory]
    [InlineData(StoryCharacter.Delita)]
    [InlineData(StoryCharacter.Milleuda)]
    public void DelitaAndMilleudaHaveNoRecruitmentPrerequisite(StoryCharacter character)
    {
        var result = _gate.Evaluate(
            character,
            Roster((character, RosterMembership.NotRecruited)));

        Assert.Equal(RecruitmentAvailability.Available, result);
    }

    [Fact]
    public void RecruitedCharacterIsNotOfferedAgain()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Delita,
            Roster((StoryCharacter.Delita, RosterMembership.Recruited)));

        Assert.Equal(RecruitmentAvailability.AlreadyRecruited, result);
    }

    [Fact]
    public void UnknownPrerequisiteStateFailsClosed()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Ovelia,
            Roster(
                (StoryCharacter.Ovelia, RosterMembership.NotRecruited),
                (StoryCharacter.Delita, RosterMembership.Unknown)));

        Assert.Equal(RecruitmentAvailability.RosterStateUnknown, result);
    }

    private static IReadOnlyDictionary<StoryCharacter, RosterMembership> Roster(
        params (StoryCharacter Character, RosterMembership Membership)[] members)
        => members.ToDictionary(member => member.Character, member => member.Membership);
}
