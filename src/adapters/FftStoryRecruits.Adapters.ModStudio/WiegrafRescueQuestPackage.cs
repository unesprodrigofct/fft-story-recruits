using System.Text.Json;
using System.Buffers.Binary;

namespace FftStoryRecruits.Adapters.ModStudio;

public sealed record WiegrafRescueQuestPackageFiles(
    string QuestJson,
    IReadOnlyDictionary<string, byte[]> Scripts,
    IReadOnlyDictionary<string, byte[]> BattleFiles,
    IReadOnlyDictionary<string, byte[]> WordFiles);

public static class WiegrafRescueQuestPackage
{
    private const string ManifestFormat = "Mod Studio side quest";
    private const int ManifestVersion = 1;

    private const int StoryProgressVariable = 110;
    private const int AfterBeliasStoryProgress = 41;
    private const int RiovanesCastlePlace = 1;
    private const int BeliasMap = 7;

    private const string QuestName = "Wiegraf Rescue";
    private const string RumorName = "WiegrafRescueRumor";
    private const string RumorReadFlag = "WiegrafRescueRumorRead";
    private const string EntryEventName = "WiegrafRumorStart";
    private const string BattleName = "WiegrafConfrontation";
    private const string WonEventName = "WiegrafConfrontationWon";
    private const string LostEventName = "WiegrafConfrontationLost";

    private const string BattleFileName = "wiegraf-rescue.entd";
    private const string EntryScriptName = "wiegraf-rumor-start.e";
    private const string WonScriptName = "wiegraf-confrontation-won.e";
    private const string LostScriptName = "wiegraf-confrontation-lost.e";
    private const string EntryWordsPath = "nxd/text/scenario/msq_fft_story_recruits_wiegraf_entry.pzd";
    private const string WonWordsPath = "nxd/text/scenario/msq_fft_story_recruits_wiegraf_won.pzd";

    /// <summary>
    /// Creates the quest package using the Death Knight ID allocated by Mod Studio.
    /// </summary>
    public static WiegrafRescueQuestPackageFiles Create(DeathKnightJobConfiguration deathKnightJob)
    {
        ArgumentNullException.ThrowIfNull(deathKnightJob);

        var manifest = new
        {
            Format = ManifestFormat,
            Version = ManifestVersion,
            Name = QuestName,
            Marker = "#FFD54F",
            Flags = new[] { RumorReadFlag },
            Rumors = new[]
            {
                new
                {
                    Name = RumorName,
                    Title = "A Knight in Peril",
                    Text = "Wiegraf Folles, the White Knight, survived the events at Belias—but now he is in grave danger. If you mean to reach him, waste no time.",
                    When = new object[]
                    {
                        new
                        {
                            Variable = StoryProgressVariable,
                            AtLeast = AfterBeliasStoryProgress
                        },
                        new { Character = 131 }
                    },
                    Read = RumorReadFlag
                }
            },
            Battles = new[]
            {
                new
                {
                    Name = BattleName,
                    Units = BattleFileName,
                    Names = new[]
                    {
                        new { Unit = 2, Name = "Milleuda" }
                    }
                }
            },
            Events = new object[]
            {
                new
                {
                    Name = EntryEventName,
                    Script = EntryScriptName,
                    Words = EntryWordsPath,
                    Setup = new { NextEvent = BattleName }
                },
                new
                {
                    Name = BattleName,
                    Battle = new
                    {
                        Units = BattleName,
                        Won = WonEventName,
                        Lost = LostEventName,
                        Protect = 3
                    },
                    Setup = new { Map = BeliasMap }
                },
                new { Name = WonEventName, Script = WonScriptName, Words = WonWordsPath },
                new { Name = LostEventName, Script = LostScriptName }
            },
            Starts = new[]
            {
                new
                {
                    Place = RiovanesCastlePlace,
                    When = new object[]
                    {
                        new { Flag = RumorReadFlag, Is = 1 },
                        new { Character = 131 }
                    },
                    Event = EntryEventName,
                    Passing = "Waits"
                }
            }
        };

        var questJson = JsonSerializer.Serialize(
            manifest,
            new JsonSerializerOptions { WriteIndented = true }) + "\n";
        var scripts = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [EntryScriptName] = CreateDialogueScript([1, 2, 3, 4, 5], [40, 3, 40, 131, 40]),
            [WonScriptName] = CreateDialogueScript([6, 7, 8, 9, 10, 11, 12], [40, 3, 40, 131, 40, 3, 40]),
            [LostScriptName] = [0xDB]
        };
        var battleFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [BattleFileName] = WiegrafQuestBattleFormation.Create(deathKnightJob.JobId)
        };

        var wordFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [CreateLocalizedWordPath(EntryWordsPath)] = QuestWordFileEncoder.Create(
            [
                new QuestWord(1, "Wiegraf: Ramza. Milleuda. I did not expect you."),
                new QuestWord(2, "Ramza: We heard you were still alive—and in danger."),
                new QuestWord(3, "Wiegraf: You heard rightly. Those creatures have me cornered."),
                new QuestWord(4, "Milleuda: Then stop wasting breath, Wiegraf. We’ll clear a path."),
                new QuestWord(5, "Wiegraf: So be it. Stand ready!")
            ]),
            [CreateLocalizedWordPath(WonWordsPath)] = QuestWordFileEncoder.Create(
            [
                new QuestWord(6, "Wiegraf: The way is clear. For now."),
                new QuestWord(7, "Ramza: Come with us, Wiegraf. You need not face this alone."),
                new QuestWord(8, "Wiegraf: I have little cause to trust a Beoulve."),
                new QuestWord(9, "Milleuda: Nor I. Yet here we stand."),
                new QuestWord(10, "Wiegraf: You ask me to fight beside you—not forget what was done."),
                new QuestWord(11, "Ramza: I ask only that you judge us by what we do next."),
                new QuestWord(12, "Wiegraf: Then I will come. But if your purpose strays from justice, I will oppose you.")
            ])
        };

        return new WiegrafRescueQuestPackageFiles(questJson, scripts, battleFiles, wordFiles);
    }

    private static byte[] CreateDialogueScript(IReadOnlyList<uint> lineIds, IReadOnlyList<ushort> speakerUnits)
    {
        if (lineIds.Count != speakerUnits.Count)
        {
            throw new ArgumentException("Each dialogue line must have a speaker.");
        }

        var script = new List<byte>();
        var lineIdBytes = new byte[sizeof(uint)];
        for (var index = 0; index < lineIds.Count; index++)
        {
            script.AddRange([0x10, 0x10, 0x11]);
            BinaryPrimitives.WriteUInt32LittleEndian(lineIdBytes, lineIds[index]);
            script.AddRange(lineIdBytes);
            script.Add((byte)speakerUnits[index]);
            script.Add((byte)(speakerUnits[index] >> 8));
            script.AddRange([0, 0, 0, 0, 0, 0, 0, 0, 0xE5, 0x01, 0x00]);
        }

        script.Add(0xDB);
        return script.ToArray();
    }

    private static string CreateLocalizedWordPath(string path)
        => $"FFTIVC/data/enhanced/{path[..^4]}.en.pzd";
}
