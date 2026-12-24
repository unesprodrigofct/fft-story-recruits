using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests;

public sealed class RecruitmentQuestProgressTests
{
    [Fact]
    public void QuestCannotUnlockBeforeGuestAppearance()
    {
        Assert.Throws<InvalidOperationException>(() => RecruitmentQuestProgress.Initial.UnlockQuest());
    }

    [Fact]
    public void StoryAndQuestMilestonesUseSeparateFlags()
    {
        var state = RecruitmentQuestProgress.Initial
            .RecordGuestAppearance()
            .UnlockQuest();

        Assert.True(state.GuestAppeared);
        Assert.True(state.QuestUnlocked);
        Assert.False(state.QuestCompleted);
        Assert.False(state.CharacterRecruited);
    }

    [Fact]
    public void DefeatKeepsQuestOpenAndDoesNotRecruitCharacter()
    {
        var state = RecruitmentQuestProgress.Initial
            .RecordGuestAppearance()
            .UnlockQuest()
            .CompleteQuest(battleWon: false);

        Assert.True(state.QuestUnlocked);
        Assert.False(state.QuestCompleted);
        Assert.False(state.CharacterRecruited);
    }

    [Fact]
    public void QuestCompletionDoesNotRecruitUntilPartyChangeSucceeds()
    {
        var state = RecruitmentQuestProgress.Initial
            .RecordGuestAppearance()
            .UnlockQuest()
            .CompleteQuest(battleWon: true)
            .ConfirmRecruitment(partyChangeSucceeded: false);

        Assert.True(state.QuestCompleted);
        Assert.False(state.CharacterRecruited);
    }

    [Fact]
    public void SuccessfulPartyChangeMarksRecruitmentAfterQuestCompletion()
    {
        var state = RecruitmentQuestProgress.Initial
            .RecordGuestAppearance()
            .UnlockQuest()
            .CompleteQuest(battleWon: true)
            .ConfirmRecruitment(partyChangeSucceeded: true);

        Assert.True(state.GuestAppeared);
        Assert.True(state.QuestUnlocked);
        Assert.True(state.QuestCompleted);
        Assert.True(state.CharacterRecruited);
    }

    [Fact]
    public void SuccessfulRecruitmentConfirmationIsIdempotent()
    {
        var state = RecruitmentQuestProgress.Initial
            .RecordGuestAppearance()
            .UnlockQuest()
            .CompleteQuest(battleWon: true);

        var recruited = state.ConfirmRecruitment(partyChangeSucceeded: true);

        Assert.Same(recruited, recruited.ConfirmRecruitment(partyChangeSucceeded: true));
    }

    [Fact]
    public void CannotCompleteQuestBeforeItIsUnlocked()
    {
        Assert.Throws<InvalidOperationException>(() =>
            RecruitmentQuestProgress.Initial.CompleteQuest(battleWon: true));
    }
}
