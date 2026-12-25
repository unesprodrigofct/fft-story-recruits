namespace FftStoryRecruits.Core.Domain;

public sealed class CampaignRecruitmentGate
{
    public CampaignRecruitmentAvailability Evaluate(
        StoryCharacter character,
        CampaignStoryState story)
    {
        ArgumentNullException.ThrowIfNull(story);

        return character switch
        {
            StoryCharacter.Delita => story.ChapterTwoStarted
                ? CampaignRecruitmentAvailability.SideQuestAvailable
                : CampaignRecruitmentAvailability.StoryProgressNotReached,
            StoryCharacter.Milleuda => EvaluateMilleuda(story),
            StoryCharacter.Wiegraf => story.BeliasDefeated
                ? CampaignRecruitmentAvailability.SideQuestAvailable
                : CampaignRecruitmentAvailability.StoryProgressNotReached,
            StoryCharacter.Ovelia => CampaignRecruitmentAvailability.RosterPrerequisiteRequired,
            _ => CampaignRecruitmentAvailability.UnknownCharacter
        };
    }

    private static CampaignRecruitmentAvailability EvaluateMilleuda(CampaignStoryState story)
    {
        if (story.ChapterTwoComplete)
        {
            return CampaignRecruitmentAvailability.WindowClosed;
        }

        return story.BaliasSwaleComplete
            ? CampaignRecruitmentAvailability.Available
            : CampaignRecruitmentAvailability.StoryProgressNotReached;
    }
}
