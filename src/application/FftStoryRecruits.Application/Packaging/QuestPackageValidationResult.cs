namespace FftStoryRecruits.Application.Packaging;

public sealed record QuestPackageIssue(QuestPackageIssueCode Code, string Message);

public sealed class QuestPackageValidationResult
{
    public QuestPackageValidationResult(IReadOnlyList<QuestPackageIssue> issues)
    {
        ArgumentNullException.ThrowIfNull(issues);
        Issues = issues;
    }

    public IReadOnlyList<QuestPackageIssue> Issues { get; }

    public bool IsValid => Issues.Count == 0;
}
