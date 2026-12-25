using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class CampaignRecruitmentGateTests
{
    private readonly CampaignRecruitmentGate _gate = new();

    [Fact]
    public void DelitaSideQuestIsUnavailableUntilChapterTwoStarts()
    {
        var result = _gate.Evaluate(StoryCharacter.Delita, new CampaignStoryState());

        Assert.Equal(CampaignRecruitmentAvailability.StoryProgressNotReached, result);
    }

    [Fact]
    public void DelitaSideQuestBecomesAvailableAtChapterTwoStart()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Delita,
            new CampaignStoryState(ChapterTwoStarted: true));

        Assert.Equal(CampaignRecruitmentAvailability.SideQuestAvailable, result);
    }

    [Fact]
    public void MilleudaIsUnavailableBeforeBaliasSwale()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Milleuda,
            new CampaignStoryState());

        Assert.Equal(CampaignRecruitmentAvailability.StoryProgressNotReached, result);
    }

    [Fact]
    public void MilleudaWindowClosesAtEndOfChapterTwo()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Milleuda,
            new CampaignStoryState(
                BaliasSwaleComplete: true,
                ChapterTwoComplete: true));

        Assert.Equal(CampaignRecruitmentAvailability.WindowClosed, result);
    }

    [Fact]
    public void MilleudaIsAvailableAfterBaliasAndBeforeChapterTwoEnds()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Milleuda,
            new CampaignStoryState(BaliasSwaleComplete: true));

        Assert.Equal(CampaignRecruitmentAvailability.Available, result);
    }

    [Fact]
    public void WiegrafIsUnavailableUntilBeliasIsDefeated()
    {
        var result = _gate.Evaluate(StoryCharacter.Wiegraf, new CampaignStoryState());

        Assert.Equal(CampaignRecruitmentAvailability.StoryProgressNotReached, result);
    }

    [Fact]
    public void WiegrafSideQuestBecomesAvailableAfterBeliasIsDefeated()
    {
        var result = _gate.Evaluate(
            StoryCharacter.Wiegraf,
            new CampaignStoryState(BeliasDefeated: true));

        Assert.Equal(CampaignRecruitmentAvailability.SideQuestAvailable, result);
    }

    [Fact]
    public void OveliaUsesHerRosterPrerequisiteInsteadOfAnInventedTimelineFlag()
    {
        var result = _gate.Evaluate(StoryCharacter.Ovelia, new CampaignStoryState());

        Assert.Equal(CampaignRecruitmentAvailability.RosterPrerequisiteRequired, result);
    }
}
