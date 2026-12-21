using FftStoryRecruits.Application.Packaging;
using Xunit;

namespace FftStoryRecruits.Application.Tests;

public sealed class ModStudioQuestPackageValidatorTests
{
    [Fact]
    public void AcceptsSupportedQuestWithPresentBoundedEventScript()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Opening", "Script": "opening.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = [0x01, 0x02] });

        Assert.True(result.IsValid);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void RejectsScriptPathTraversal()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Opening", "Script": "../outside.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(quest, new Dictionary<string, byte[]>());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidScriptPath);
    }

    [Fact]
    public void RejectsScriptsLargerThanFrameworkLimit()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Opening", "Script": "opening.bin" }
              ]
            }
            """;
        var script = new byte[ModStudioQuestPackageValidator.MaximumScriptBytes + 1];

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = script });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.ScriptTooLarge);
    }

    [Fact]
    public void ReportsManifestReferenceWithoutBundledScript()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Opening", "Script": "opening.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(quest, new Dictionary<string, byte[]>());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.MissingScript);
    }

    [Fact]
    public void AcceptsFrameworkFieldNamesWithoutCaseSensitivity()
    {
        const string quest = """
            {
              "format": "Mod Studio side quest",
              "version": 1,
              "events": [
                { "name": "Opening", "script": "opening.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = [0x01] });

        Assert.True(result.IsValid);
    }
}
