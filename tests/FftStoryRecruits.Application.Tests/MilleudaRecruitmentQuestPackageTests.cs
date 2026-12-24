using System.Text;
using System.Text.Json;
using FftStoryRecruits.Adapters.ModStudio;
using FftStoryRecruits.Application.Packaging;
using Xunit;

namespace FftStoryRecruits.Application.Tests;

public sealed class MilleudaRecruitmentQuestPackageTests
{
    private const byte TestAllocatedDeathKnightJobId = 174;

    [Fact]
    public void CreatesLenalianQuestWithConfigurableChapterWindowAndMilleudaOnlyVictory()
    {
        // Fixture values exercise serialization; they are not asserted as game mappings.
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));

        var validation = ModStudioQuestPackageValidator.Validate(
            files.QuestJson,
            files.Scripts,
            files.BattleFiles);
        Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Issues.Select(issue => issue.Message)));

        using var document = JsonDocument.Parse(files.QuestJson);
        var root = document.RootElement;
        var rumor = root.GetProperty("Rumors")[0];
        Assert.Equal("A Matter at Lenalia", rumor.GetProperty("Title").GetString());
        Assert.Equal(
            "A matter requiring Ramza Beoulve’s attention awaits at Lenalian Plateau.",
            rumor.GetProperty("Text").GetString());
        Assert.Equal(4, rumor.GetProperty("When").GetArrayLength());
        Assert.Equal(110, rumor.GetProperty("When")[0].GetProperty("Variable").GetInt32());
        Assert.Equal(740, rumor.GetProperty("When")[0].GetProperty("AtLeast").GetInt32());
        Assert.Equal(790, rumor.GetProperty("When")[1].GetProperty("AtMost").GetInt32());
        Assert.Equal("MilleudaBattleWon", rumor.GetProperty("When")[2].GetProperty("Flag").GetString());
        Assert.Equal(0, rumor.GetProperty("When")[2].GetProperty("Is").GetInt32());
        Assert.Equal("MilleudaRecruitmentResolved", rumor.GetProperty("When")[3].GetProperty("Flag").GetString());
        Assert.Equal(0, rumor.GetProperty("When")[3].GetProperty("Is").GetInt32());
        Assert.Equal("MilleudaRumorRead", rumor.GetProperty("Read").GetString());

        var start = root.GetProperty("Starts")[0];
        Assert.Equal(29, start.GetProperty("Place").GetInt32());
        Assert.Equal("MilleudaBattle", start.GetProperty("Event").GetString());
        var conditions = start.GetProperty("When").EnumerateArray().ToArray();
        Assert.Equal(5, conditions.Length);
        Assert.Equal(110, conditions[0].GetProperty("Variable").GetInt32());
        Assert.Equal(740, conditions[0].GetProperty("AtLeast").GetInt32());
        Assert.Equal(110, conditions[1].GetProperty("Variable").GetInt32());
        Assert.Equal(790, conditions[1].GetProperty("AtMost").GetInt32());
        Assert.Equal("MilleudaRumorRead", conditions[2].GetProperty("Flag").GetString());
        Assert.Equal(1, conditions[2].GetProperty("Is").GetInt32());
        Assert.Equal("MilleudaBattleWon", conditions[3].GetProperty("Flag").GetString());
        Assert.Equal(0, conditions[3].GetProperty("Is").GetInt32());
        Assert.Equal("MilleudaRecruitmentResolved", conditions[4].GetProperty("Flag").GetString());
        Assert.Equal(0, conditions[4].GetProperty("Is").GetInt32());

        var battleEvent = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaBattle");
        Assert.Equal(77, battleEvent.GetProperty("Setup").GetProperty("Map").GetInt32());
        Assert.Equal("MilleudaEntry", battleEvent.GetProperty("Battle").GetProperty("Start").GetString());
        Assert.Equal("MilleudaWon", battleEvent.GetProperty("Battle").GetProperty("Won").GetString());
        Assert.Equal(1, battleEvent.GetProperty("Battle").GetProperty("WonWhen").GetProperty("Beaten").GetInt32());
        var deploy = battleEvent.GetProperty("Battle").GetProperty("Deploy")[0];
        Assert.Equal(5, deploy.GetProperty("Units").GetInt32());
        Assert.Equal("East", deploy.GetProperty("Facing").GetString());
        Assert.Equal(
            new[] { (0, 3), (1, 3), (2, 3), (0, 4), (1, 4), (2, 4), (0, 5), (1, 5), (2, 5) },
            deploy.GetProperty("Squares").EnumerateArray()
                .Select(square => (square[0].GetInt32(), square[1].GetInt32()))
                .ToArray());
        Assert.All(deploy.GetProperty("Squares").EnumerateArray(), square =>
        {
            var x = square[0].GetInt32();
            var y = square[1].GetInt32();
            Assert.InRange(x, 0, 10);
            Assert.InRange(y, 0, 10);
            Assert.False(x == 9 && y == 1);
        });
        var entryEvent = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaEntry");
        Assert.True(entryEvent.TryGetProperty("Script", out _));
        Assert.False(entryEvent.TryGetProperty("Setup", out _));

        var formation = files.BattleFiles["milleuda-recruitment.entd"];
        Assert.Equal(MilleudaRecruitmentBattleFormation.Create(TestAllocatedDeathKnightJobId), formation);
        Assert.Equal((byte)174, formation[10]);
        Assert.Equal((byte)0xFE, formation[3]); // Character level remains party-scaled/random.
        Assert.Equal((byte)2, formation[8]); // Fell Knight is generic job 76, relative to job 74.
        Assert.Equal((byte)4, formation[9]); // Death Knight battle job level.
        for (var slot = 2; slot <= 7; slot++)
        {
            var offset = (slot - 1) * EntdUnitEncoder.UnitSize;
            Assert.Equal((byte)6, formation[offset + 3]); // Soldier character level is fixed at 6.
            Assert.Equal((byte)(formation[offset + 10] - 74), formation[offset + 8]); // Career job matches MainJob.
            Assert.Equal((byte)6, formation[offset + 9]); // Enemy career job level.
            Assert.Equal((byte)0xFE, formation[offset + 11]); // Framework random secondary command/abilities.
        }
        Assert.Single(files.JobFiles);
        Assert.Contains("ModStudioJobs/Death Knight/job.json", files.JobFiles.Keys);
        using var jobDocument = JsonDocument.Parse(
            Encoding.UTF8.GetString(files.JobFiles["ModStudioJobs/Death Knight/job.json"]));
        Assert.Equal(
            new[] { 165, 164 },
            jobDocument.RootElement.GetProperty("Skillset").GetProperty("Actions")
                .EnumerateArray().Select(action => action.GetInt32()).ToArray());
        Assert.Equal((byte)0, (byte)(formation[1] & 0x10));

        Assert.Contains(root.GetProperty("Flags").EnumerateArray(),
            element => element.GetString() == "MilleudaBattleWon");
        var wonEvent = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaWon");
        var flagInScript = wonEvent.GetProperty("FlagsInScript")[0];
        Assert.Equal(273, flagInScript.GetProperty("At").GetInt32());
        Assert.Equal("MilleudaBattleWon", flagInScript.GetProperty("Flag").GetString());

        var wonScript = files.Scripts["milleuda-won.e"];
        Assert.Equal(
            new byte[] { 0xB0, 0x00, 0x00, 0x01, 0x00, 0xDB },
            wonScript[272..278]);

        var recruitmentScene = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaRecruitmentScene");
        var recruitmentFlag = recruitmentScene.GetProperty("FlagsInScript")[0];
        Assert.Equal(13, recruitmentFlag.GetProperty("At").GetInt32());
        Assert.Equal("MilleudaRecruitmentResolved", recruitmentFlag.GetProperty("Flag").GetString());
        var recruitmentScript = files.Scripts["milleuda-recruitment.e"];
        Assert.Equal(
            new byte[] { 0xF1, 0x3C, 0x00, 0x78, 0x07, 0x00, 0xE5, 0x38, 0x00, 0xF1, 0x5A, 0x00 },
            recruitmentScript[..12]);
        Assert.Equal((byte)0xB0, recruitmentScript[12]);

        Assert.Equal(2, files.WordFiles.Count);
        var allWords = string.Join(' ', files.WordFiles.Values.Select(bytes => Encoding.UTF8.GetString(bytes)));
        Assert.Contains("You died. Yet here you stand.", allWords);
        Assert.Contains("black armor and name of a Death Knight", allWords);
        Assert.DoesNotContain("Zodiac Stone", allWords);
    }

    [Fact]
    public void WotlModeReferencesJob165WithoutBundlingIt()
    {
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.UseWotlRestoration());

        Assert.Empty(files.JobFiles);
        var formation = files.BattleFiles["milleuda-recruitment.entd"];
        Assert.Equal((byte)165, formation[10]);
    }

    [Fact]
    public void RecruitsLevelOneMilleudaFromSeparatePostBattleSceneUnit()
    {
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));

        var battle = files.BattleFiles["milleuda-recruitment.entd"];
        Assert.Equal((byte)4, battle[9]);
        Assert.Equal((byte)0, (byte)(battle[1] & 0x10)); // The level-4 enemy is not recruited directly.

        using var document = JsonDocument.Parse(files.QuestJson);
        var sceneEvent = document.RootElement.GetProperty("Events")
            .EnumerateArray().Single(element => element.GetProperty("Name").GetString() == "MilleudaRecruitmentScene");
        Assert.Equal("MilleudaPartyUnits", sceneEvent.GetProperty("Setup").GetProperty("SceneUnits").GetString());
        Assert.Equal(77, sceneEvent.GetProperty("Setup").GetProperty("Map").GetInt32());

        var partyUnit = files.BattleFiles["milleuda-party.entd"];
        Assert.Equal((byte)131, partyUnit[32]);
        Assert.Equal((byte)75, partyUnit[2]);
        Assert.Equal((byte)TestAllocatedDeathKnightJobId, partyUnit[10]);
        Assert.Equal((byte)1, partyUnit[9]);
        Assert.Equal((byte)0xFE, partyUnit[3]);
        Assert.NotEqual((byte)0, (byte)(partyUnit[1] & 0x10)); // The separate level-1 scene unit joins.
        Assert.Equal((byte)0, (byte)((partyUnit[24] & 0x30) >> 4)); // The join unit is on the player team.

        Assert.Single(document.RootElement.GetProperty("Starts").EnumerateArray());
    }

    [Fact]
    public void BattleOpeningAndVictoryDialogueUseBattleSpeechBoxes()
    {
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));

        AssertDialogueUsesBattleSpeechBoxes(files.Scripts["milleuda-entry.e"], lineCount: 4, initialCameraSetupLength: 31);
        AssertDialogueUsesBattleSpeechBoxes(files.Scripts["milleuda-won.e"], lineCount: 5, initialCameraSetupLength: 37);

        var entryScript = files.Scripts["milleuda-entry.e"];
        Assert.Equal((byte)0x19, entryScript[0]); // Initial camera.
        Assert.Equal((byte)0xE5, entryScript[17]); // Wait for camera.
        Assert.Equal((byte)0x11, entryScript[20]); // Stand all units before dialogue.
        Assert.Equal((byte)0x02, entryScript[23]); // STAND animation.
        Assert.Equal((byte)0x4D, entryScript[26]); // 30-frame formation wait.
        Assert.Equal((byte)0x1E, entryScript[27]);
        Assert.Equal((byte)0xF1, entryScript[28]); // 50-frame wait before first line.
        Assert.Equal((byte)0x32, entryScript[29]);
        Assert.Equal((byte)0x1F, entryScript[31]); // First speaker focus follows setup.
    }

    [Fact]
    public void WonDialogueAnimatesOnlyMilleudaAndLeavesHerKneeling()
    {
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));
        var script = files.Scripts["milleuda-won.e"];

        Assert.Equal(new byte[] { 0x11, 131, 0, 2, 0, 0 }, script[20..26]);
        Assert.Equal(new byte[] { 0x4D, 0x1E }, script[26..28]);
        Assert.Equal(new byte[] { 0x11, 131, 0, 22, 0, 0 }, script[28..34]);
        Assert.Equal(new byte[] { 0xF1, 0x32, 0 }, script[34..37]);
        Assert.Equal((byte)0x1F, script[37]); // Speaker focus starts after the existing 50-frame wait.
    }

    [Fact]
    public void StartsRecruitmentDirectlyAfterWonEventWithoutReturningToMap()
    {
        var files = MilleudaRecruitmentQuestPackage.Create(
            firstAvailableStoryProgress: 740,
            lastAvailableStoryProgress: 790,
            deathKnightJob: DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));
        using var document = JsonDocument.Parse(files.QuestJson);
        var root = document.RootElement;
        var wonEvent = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaWon");
        var recruitmentScene = root.GetProperty("Events").EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "MilleudaRecruitmentScene");

        Assert.Equal(
            "MilleudaRecruitmentScene",
            wonEvent.GetProperty("Setup").GetProperty("NextEvent").GetString());
        Assert.Single(root.GetProperty("Starts").EnumerateArray());
        Assert.Equal("MilleudaBattle", root.GetProperty("Starts")[0].GetProperty("Event").GetString());
        Assert.Equal(
            "MilleudaPartyUnits",
            recruitmentScene.GetProperty("Setup").GetProperty("SceneUnits").GetString());
        Assert.Equal("MilleudaRecruitmentResolved",
            recruitmentScene.GetProperty("FlagsInScript")[0].GetProperty("Flag").GetString());
        Assert.NotEqual((byte)0,
            (byte)(files.BattleFiles["milleuda-party.entd"][1] & 0x10)); // Existing scene unit still joins.
    }

    [Fact]
    public void RejectsAnInvertedOrOutOfRangeStoryProgressWindow()
    {
        Assert.Throws<ArgumentException>(
            () => MilleudaRecruitmentQuestPackage.Create(40, 22, DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId)));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => MilleudaRecruitmentQuestPackage.Create(-1, 40, DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId)));
    }

    private static void AssertDialogueUsesBattleSpeechBoxes(
        byte[] script,
        int lineCount,
        int initialCameraSetupLength)
    {
        const int focusAndDialogueLength = 47;
        const int displayMessageAndWaitLength = 21;

        for (var lineIndex = 0; lineIndex < lineCount; lineIndex++)
        {
            var focusOffset = initialCameraSetupLength + (lineIndex * focusAndDialogueLength);
            Assert.Equal((byte)0x1F, script[focusOffset]);
            Assert.Equal((byte)0x19, script[focusOffset + 6]);
            Assert.Equal((byte)0xE5, script[focusOffset + 23]);
            Assert.Equal((byte)0x04, script[focusOffset + 24]);

            var messageOffset = focusOffset + focusAndDialogueLength - displayMessageAndWaitLength;
            Assert.Equal((byte)0x10, script[messageOffset]);
            Assert.Equal((byte)0x70, script[messageOffset + 2]);
        }
    }
}
