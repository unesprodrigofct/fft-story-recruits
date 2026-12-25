namespace FftStoryRecruits.Core.Domain;

public sealed record CampaignStoryState(
    bool ChapterTwoStarted = false,
    bool BaliasSwaleComplete = false,
    bool ChapterTwoComplete = false,
    bool BeliasDefeated = false);
