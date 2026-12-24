namespace FftStoryRecruits.Core.Domain;

public sealed record RecruitmentQuestProgress
{
    private RecruitmentQuestProgress(
        bool guestAppeared,
        bool questUnlocked,
        bool questCompleted,
        bool characterRecruited)
    {
        GuestAppeared = guestAppeared;
        QuestUnlocked = questUnlocked;
        QuestCompleted = questCompleted;
        CharacterRecruited = characterRecruited;
    }

    public static RecruitmentQuestProgress Initial { get; } = new(false, false, false, false);

    public bool GuestAppeared { get; }

    public bool QuestUnlocked { get; }

    public bool QuestCompleted { get; }

    public bool CharacterRecruited { get; }

    public RecruitmentQuestProgress RecordGuestAppearance()
        => GuestAppeared ? this : new(true, QuestUnlocked, QuestCompleted, CharacterRecruited);

    public RecruitmentQuestProgress UnlockQuest()
    {
        if (!GuestAppeared)
        {
            throw new InvalidOperationException("The quest cannot unlock before the guest appearance.");
        }

        return QuestUnlocked ? this : new(GuestAppeared, true, QuestCompleted, CharacterRecruited);
    }

    public RecruitmentQuestProgress CompleteQuest(bool battleWon)
    {
        if (!QuestUnlocked)
        {
            throw new InvalidOperationException("The quest cannot complete before it is unlocked.");
        }

        return !battleWon || QuestCompleted
            ? this
            : new(GuestAppeared, QuestUnlocked, true, CharacterRecruited);
    }

    public RecruitmentQuestProgress ConfirmRecruitment(bool partyChangeSucceeded)
    {
        if (!QuestCompleted)
        {
            throw new InvalidOperationException("Recruitment cannot be confirmed before quest completion.");
        }

        return !partyChangeSucceeded || CharacterRecruited
            ? this
            : new(GuestAppeared, QuestUnlocked, QuestCompleted, true);
    }
}
