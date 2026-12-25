using FftStoryRecruits.Application.Packaging;
using Xunit;

namespace FftStoryRecruits.Application.Tests;

public sealed class ModStudioQuestPackageValidatorTests
{
    [Fact]
    public void AcceptsBattleWithValidDeployAreas()
    {
        var result = ValidateBattleDeploy(
            """[{"Squares":[[8,13],[9,13],[8,14]],"Units":3,"Facing":"South"},{"Squares":[[0,5],[0,6]],"Units":2,"Facing":"East","Upper":true}]""");

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Issues.Select(issue => issue.Message)));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[{}]")]
    [InlineData("""[{"Squares":[],"Units":1,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0,0],[0,0]],"Units":1,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0]],"Units":1,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[-1,0]],"Units":1,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[1.5,0]],"Units":1,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0,0],[5,0]],"Units":2,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0,0]],"Units":0,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0,0]],"Units":2,"Facing":"South"}]""")]
    [InlineData("""[{"Squares":[[0,0]],"Units":1,"Facing":"Northwest"}]""")]
    [InlineData("""[{"Squares":[[0,0]],"Units":1,"Facing":"South","Upper":"true"}]""")]
    [InlineData("""[{"Squares":[[0,0]],"Units":1,"Facing":"South"},{"Squares":[[1,0]],"Units":1,"Facing":"North"},{"Squares":[[2,0]],"Units":1,"Facing":"East"}]""")]
    public void RejectsInvalidBattleDeployAreas(string deployJson)
    {
        var result = ValidateBattleDeploy(deployJson);

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidEvent);
    }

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

    [Fact]
    public void RejectsQuestBattleWhoseUnitFileIsMissing()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [{ "Name": "Opening", "Script": "opening.bin" }]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = [0x01] },
            new Dictionary<string, byte[]>());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.MissingBattleFile);
    }

    [Fact]
    public void RejectsQuestBattleUnitFileWithIncorrectLength()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [{ "Name": "Opening", "Script": "opening.bin" }]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = [0x01] },
            new Dictionary<string, byte[]> { ["rescue.entd"] = new byte[639] });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidBattleFile);
    }

    [Fact]
    public void RejectsBattleEventWithUnresolvedVictoryEvent()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [
                { "Name": "Fight", "Battle": { "Units": "Rescue", "Won": "Recruit" } },
                { "Name": "Opening", "Script": "opening.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["opening.bin"] = [0x01] },
            new Dictionary<string, byte[]> { ["rescue.entd"] = new byte[640] });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.UnresolvedEventReference);
    }

    [Fact]
    public void RejectsProtectedGuestBattleWithoutLossEvent()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [
                { "Name": "Fight", "Battle": { "Units": "Rescue", "Won": "After", "Protect": 2 } },
                { "Name": "After", "Script": "after.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["after.bin"] = [0x01] },
            new Dictionary<string, byte[]> { ["rescue.entd"] = new byte[640] });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidEvent);
    }

    [Fact]
    public void RejectsProtectedUnitIndexOutsideBattleSlots()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [
                { "Name": "Fight", "Battle": { "Units": "Rescue", "Won": "After", "Protect": 17, "Lost": "Retry" } },
                { "Name": "After", "Script": "after.bin" },
                { "Name": "Retry", "Script": "retry.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["after.bin"] = [0x01], ["retry.bin"] = [0x01] },
            new Dictionary<string, byte[]> { ["rescue.entd"] = new byte[640] });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidEvent);
    }

    [Fact]
    public void AcceptsFrameworkBattleEventReferencingExistingGameBattleNumber()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Fight", "Battle": { "Units": 7, "Won": "After" } },
                { "Name": "After", "Script": "after.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["after.bin"] = [0x01] });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void RejectsEventReferenceWithDifferentCaseFromDeclaredName()
    {
        const string quest = """
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Events": [
                { "Name": "Fight", "Battle": { "Units": 7, "Won": "after" } },
                { "Name": "After", "Script": "after.bin" }
              ]
            }
            """;

        var result = ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["after.bin"] = [0x01] });

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.UnresolvedEventReference);
    }

    [Fact]
    public void RejectsRumorReadFlagThatIsNotDeclared()
    {
        var result = ModStudioQuestPackageValidator.Validate(
            EntryQuest(readFlag: "MissingRumorFlag"),
            EntryScripts(),
            EntryBattleFiles());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.UnresolvedEventReference);
    }

    [Theory]
    [InlineData("OtherFlag", 1)]
    [InlineData("WiegrafRescueRumorRead", 0)]
    public void RejectsStartThatDoesNotWaitForRumorReadFlag(string flag, int value)
    {
        var result = ModStudioQuestPackageValidator.Validate(
            EntryQuest(startFlag: flag, startFlagValue: value),
            EntryScripts(),
            EntryBattleFiles());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.UnresolvedEventReference);
    }

    [Fact]
    public void RejectsStartWhoseNextEventIsNotDeclared()
    {
        var result = ModStudioQuestPackageValidator.Validate(
            EntryQuest(nextEvent: "MissingBattle"),
            EntryScripts(),
            EntryBattleFiles());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.UnresolvedEventReference);
    }

    [Fact]
    public void RejectsInvalidQuestMarkerColor()
    {
        var result = ModStudioQuestPackageValidator.Validate(
            EntryQuest(marker: "gold"),
            EntryScripts(),
            EntryBattleFiles());

        Assert.Contains(result.Issues, issue => issue.Code == QuestPackageIssueCode.InvalidMarker);
    }

    [Fact]
    public void AcceptsRumorGatedStartAtBeliasLocationThatChainsToQuestBattle()
    {
        var result = ModStudioQuestPackageValidator.Validate(
            EntryQuest(),
            EntryScripts(),
            EntryBattleFiles());

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Issues.Select(issue => issue.Message)));
        Assert.Empty(result.Issues);
    }

    private static QuestPackageValidationResult ValidateBattleDeploy(string deployJson)
    {
        var quest = $$$"""
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Battles": [{ "Name": "Rescue", "Units": "rescue.entd" }],
              "Events": [
                { "Name": "Fight", "Battle": {
                  "Units": "Rescue", "Won": "After", "Deploy": {{{deployJson}}}
                }},
                { "Name": "After", "Script": "after.bin" }
              ]
            }
            """;

        return ModStudioQuestPackageValidator.Validate(
            quest,
            new Dictionary<string, byte[]> { ["after.bin"] = [0x01] },
            new Dictionary<string, byte[]> { ["rescue.entd"] = new byte[640] });
    }

    private static string EntryQuest(
        string readFlag = "WiegrafRescueRumorRead",
        string startFlag = "WiegrafRescueRumorRead",
        int startFlagValue = 1,
        string nextEvent = "WiegrafConfrontation",
        string marker = "#FFD54F")
        => $$"""
            {
              "Format": "Mod Studio side quest",
              "Version": 1,
              "Name": "Wiegraf Rescue",
              "Flags": ["WiegrafRescueRumorRead"],
              "Marker": "{{marker}}",
              "Rumors": [
                {
                  "Name": "WiegrafRescueRumor",
                  "Title": "A Knight Near Belias",
                  "Text": "A wounded knight has been seen near the place where Belias fell.",
                  "When": [{ "Variable": 110, "AtLeast": 41 }],
                  "Read": "{{readFlag}}"
                }
              ],
              "Battles": [
                {
                  "Name": "WiegrafConfrontation",
                  "Units": "wiegraf-rescue.entd",
                  "Names": [{ "Unit": 2, "Name": "Milleuda" }]
                }
              ],
              "Events": [
                {
                  "Name": "WiegrafRumorStart",
                  "Script": "wiegraf-rumor-start.e",
                  "Setup": { "NextEvent": "{{nextEvent}}" }
                },
                {
                  "Name": "WiegrafConfrontation",
                  "Battle": {
                    "Units": "WiegrafConfrontation",
                    "Won": "WiegrafConfrontationWon",
                    "Lost": "WiegrafConfrontationLost",
                    "Protect": 3
                  },
                  "Setup": { "Map": 7 }
                },
                { "Name": "WiegrafConfrontationWon", "Script": "wiegraf-confrontation-won.e" },
                { "Name": "WiegrafConfrontationLost", "Script": "wiegraf-confrontation-lost.e" }
              ],
              "Starts": [
                {
                  "Place": 1,
                  "When": [{ "Flag": "{{startFlag}}", "Is": {{startFlagValue}} }],
                  "Event": "WiegrafRumorStart",
                  "Passing": "Waits"
                }
              ]
            }
            """;

    private static IReadOnlyDictionary<string, byte[]> EntryScripts()
        => new Dictionary<string, byte[]>
        {
            ["wiegraf-rumor-start.e"] = [0xDB],
            ["wiegraf-confrontation-won.e"] = [0xDB],
            ["wiegraf-confrontation-lost.e"] = [0xDB]
        };

    private static IReadOnlyDictionary<string, byte[]> EntryBattleFiles()
        => new Dictionary<string, byte[]>
        {
            ["wiegraf-rescue.entd"] = new byte[640]
        };
}
