using System.Text;
using System.Text.Json;
using FftStoryRecruits.Adapters.ModStudio;
using FftStoryRecruits.Application.Packaging;
using Xunit;

namespace FftStoryRecruits.Application.Tests;

public sealed class WiegrafRescueQuestPackageTests
{
    private const byte TestAllocatedDeathKnightJobId = 142;

    [Fact]
    public void CreatesRumorGatedEntryPackageWithFrameworkOwnedIds()
    {
        var files = WiegrafRescueQuestPackage.Create(DeathKnightJobConfiguration.CreateStandalone(TestAllocatedDeathKnightJobId));
        var manifest = files.QuestJson;
        var scripts = files.Scripts;
        var battleFiles = files.BattleFiles;

        var validation = ModStudioQuestPackageValidator.Validate(manifest, scripts, battleFiles);
        Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Issues.Select(issue => issue.Message)));

        using var document = JsonDocument.Parse(manifest);
        var root = document.RootElement;
        Assert.Equal("#FFD54F", root.GetProperty("Marker").GetString());

        var rumor = root.GetProperty("Rumors")[0];
        Assert.Equal("WiegrafRescueRumor", rumor.GetProperty("Name").GetString());
        Assert.False(rumor.TryGetProperty("Towns", out _));
        Assert.Equal("WiegrafRescueRumorRead", rumor.GetProperty("Read").GetString());
        Assert.Equal("A Knight in Peril", rumor.GetProperty("Title").GetString());
        Assert.Equal(
            "Wiegraf Folles, the White Knight, survived the events at Belias—but now he is in grave danger. If you mean to reach him, waste no time.",
            rumor.GetProperty("Text").GetString());
        var rumorCondition = rumor.GetProperty("When")[0];
        Assert.Equal(110, rumorCondition.GetProperty("Variable").GetInt32());
        Assert.Equal(41, rumorCondition.GetProperty("AtLeast").GetInt32());
        Assert.Equal(131, rumor.GetProperty("When")[1].GetProperty("Character").GetInt32());

        var start = root.GetProperty("Starts")[0];
        Assert.Equal(1, start.GetProperty("Place").GetInt32());
        Assert.Equal("WiegrafRumorStart", start.GetProperty("Event").GetString());
        var startConditions = start.GetProperty("When").EnumerateArray().ToArray();
        Assert.Equal(2, startConditions.Length);
        Assert.Equal("WiegrafRescueRumorRead", startConditions[0].GetProperty("Flag").GetString());
        Assert.Equal(1, startConditions[0].GetProperty("Is").GetInt32());
        Assert.Equal(131, startConditions[1].GetProperty("Character").GetInt32());

        var battleName = root.GetProperty("Battles")[0].GetProperty("Name").GetString();
        Assert.Equal("WiegrafConfrontation", battleName);
        var namedUnit = root.GetProperty("Battles")[0].GetProperty("Names")[0];
        Assert.Equal(2, namedUnit.GetProperty("Unit").GetInt32());
        Assert.Equal("Milleuda", namedUnit.GetProperty("Name").GetString());

        var events = root.GetProperty("Events");
        var entryEvent = events.EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "WiegrafRumorStart");
        Assert.Equal("WiegrafConfrontation", entryEvent.GetProperty("Setup").GetProperty("NextEvent").GetString());
        Assert.True(entryEvent.TryGetProperty("Words", out _));

        var battleEvent = events.EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "WiegrafConfrontation");
        Assert.Equal(7, battleEvent.GetProperty("Setup").GetProperty("Map").GetInt32());
        Assert.Equal(3, battleEvent.GetProperty("Battle").GetProperty("Protect").GetInt32());
        Assert.Equal("WiegrafConfrontationWon", battleEvent.GetProperty("Battle").GetProperty("Won").GetString());
        Assert.Equal("WiegrafConfrontationLost", battleEvent.GetProperty("Battle").GetProperty("Lost").GetString());
        Assert.False(battleEvent.GetProperty("Battle").TryGetProperty("WonWhen", out _));
        Assert.False(battleEvent.GetProperty("Battle").TryGetProperty("Retry", out _));
        Assert.False(root.TryGetProperty("Retry", out _));
        Assert.False(battleEvent.GetProperty("Battle").TryGetProperty("Deploy", out _));
        Assert.False(battleEvent.GetProperty("Setup").TryGetProperty("DeployArea1", out _));
        Assert.False(battleEvent.GetProperty("Setup").TryGetProperty("DeployArea2", out _));

        var wonEvent = events.EnumerateArray()
            .Single(element => element.GetProperty("Name").GetString() == "WiegrafConfrontationWon");
        Assert.True(wonEvent.TryGetProperty("Words", out _));

        var battleFile = battleFiles["wiegraf-rescue.entd"];
        Assert.Equal(WiegrafQuestBattleFormation.Create(TestAllocatedDeathKnightJobId), battleFile);
        for (var slot = 1; slot <= 8; slot++)
        {
            var unitFlags = battleFile[(slot - 1) * EntdUnitEncoder.UnitSize + 1];
            Assert.Equal(slot == 3, (unitFlags & 0x10) != 0);
        }
        Assert.True(scripts["wiegraf-rumor-start.e"].Length > 1);
        Assert.True(scripts["wiegraf-confrontation-won.e"].Length > 1);
        Assert.Contains(files.WordFiles.Keys, path => path.EndsWith(".en.pzd", StringComparison.Ordinal));
        Assert.Equal(2, files.WordFiles.Count);
        Assert.Contains("wiegraf_entry", string.Join("|", files.WordFiles.Keys), StringComparison.Ordinal);
        Assert.Contains("wiegraf_won", string.Join("|", files.WordFiles.Keys), StringComparison.Ordinal);
        var allWords = string.Join(' ', files.WordFiles.Values.Select(bytes => Encoding.UTF8.GetString(bytes)));
        Assert.Contains("We heard you were still alive—and in danger.", allWords);
        Assert.Contains("I will oppose you.", allWords);
    }
}
