using System.Buffers.Binary;
using System.Text;
using System.Text.Json;

namespace FftStoryRecruits.Adapters.ModStudio;

public sealed record MilleudaRecruitmentQuestPackageFiles(
    string QuestJson,
    IReadOnlyDictionary<string, byte[]> Scripts,
    IReadOnlyDictionary<string, byte[]> BattleFiles,
    IReadOnlyDictionary<string, byte[]> WordFiles,
    IReadOnlyDictionary<string, byte[]> JobFiles);

public static class MilleudaRecruitmentQuestPackage
{
    private const string ManifestFormat = "Mod Studio side quest";
    private const int ManifestVersion = 1;
    private const int StoryProgressVariable = 110;
    private const int LenalianPlateauPlace = 29;
    private const int LenalianPlateauMap = 77;
    private const string QuestName = "Milleuda Recruitment";
    private const string RumorReadFlag = "MilleudaRumorRead";
    private const string BattleWonFlag = "MilleudaBattleWon";
    private const string RecruitmentResolvedFlag = "MilleudaRecruitmentResolved";
    private const string EntryEventName = "MilleudaEntry";
    private const string BattleEventName = "MilleudaBattle";
    private const string WonEventName = "MilleudaWon";
    private const string RecruitmentSceneName = "MilleudaRecruitmentScene";
    private const string PartyUnitsName = "MilleudaPartyUnits";
    private const string BattleFileName = "milleuda-recruitment.entd";
    private const string PartyFileName = "milleuda-party.entd";
    private const string EntryScriptName = "milleuda-entry.e";
    private const string WonScriptName = "milleuda-won.e";
    private const string RecruitmentScriptName = "milleuda-recruitment.e";
    private const string EntryWordsPath = "nxd/text/scenario/msq_fft_story_recruits_milleuda_recruitment_entry.pzd";
    private const string WonWordsPath = "nxd/text/scenario/msq_fft_story_recruits_milleuda_recruitment_won.pzd";
    private const byte BattleSpeechBox = 0x70;
    private const byte CameraTask = 0x04;

    /// <summary>
    /// Creates the quest package using a job ID already allocated by Mod Studio.
    /// Story-progress values are caller-supplied because their game mapping
    /// remains unverified.
    /// </summary>
    public static MilleudaRecruitmentQuestPackageFiles Create(
        int firstAvailableStoryProgress,
        int lastAvailableStoryProgress,
        DeathKnightJobConfiguration deathKnightJob)
    {
        ArgumentNullException.ThrowIfNull(deathKnightJob);

        if (firstAvailableStoryProgress is < 0 or > ushort.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(firstAvailableStoryProgress));
        }

        if (lastAvailableStoryProgress is < 0 or > ushort.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(lastAvailableStoryProgress));
        }

        if (firstAvailableStoryProgress > lastAvailableStoryProgress)
        {
            throw new ArgumentException(
                "The first available story progress must not exceed the last available progress.");
        }

        var manifest = new
        {
            Format = ManifestFormat,
            Version = ManifestVersion,
            Name = QuestName,
            Marker = "#191919",
            Flags = new[] { RumorReadFlag, BattleWonFlag, RecruitmentResolvedFlag },
            Rumors = new[]
            {
                new
                {
                    Name = "MilleudaRecruitmentRumor",
                    Title = "A Matter at Lenalia",
                    Text = "A matter requiring Ramza Beoulve’s attention awaits at Lenalian Plateau.",
                    When = new object[]
                    {
                        new { Variable = StoryProgressVariable, AtLeast = firstAvailableStoryProgress },
                        new { Variable = StoryProgressVariable, AtMost = lastAvailableStoryProgress },
                        new { Flag = BattleWonFlag, Is = 0 },
                        new { Flag = RecruitmentResolvedFlag, Is = 0 }
                    },
                    Read = RumorReadFlag
                }
            },
            Battles = new object[]
            {
                new
                {
                    Name = BattleEventName,
                    Units = BattleFileName,
                    Names = new[] { new { Unit = 1, Name = "Milleuda" } }
                },
                new
                {
                    Name = PartyUnitsName,
                    Units = PartyFileName,
                    Names = new[] { new { Unit = 1, Name = "Milleuda" } }
                }
            },
            Events = new object[]
            {
                new
                {
                    Name = EntryEventName,
                    Script = EntryScriptName,
                    Words = EntryWordsPath
                },
                new
                {
                    Name = BattleEventName,
                    Battle = new
                    {
                        Units = BattleEventName,
                        Start = EntryEventName,
                        Won = WonEventName,
                        WonWhen = new { Beaten = 1 },
                        Deploy = new[]
                        {
                            new
                            {
                                Squares = new[]
                                {
                                    new[] { 0, 3 }, new[] { 1, 3 }, new[] { 2, 3 },
                                    new[] { 0, 4 }, new[] { 1, 4 }, new[] { 2, 4 },
                                    new[] { 0, 5 }, new[] { 1, 5 }, new[] { 2, 5 }
                                },
                                Units = 5,
                                Facing = "East"
                            }
                        }
                    },
                    Setup = new { Map = LenalianPlateauMap }
                },
                new
                {
                    Name = WonEventName,
                    Script = WonScriptName,
                    Words = WonWordsPath,
                    Setup = new { NextEvent = RecruitmentSceneName },
                    FlagsInScript = new[]
                    {
                        new { At = GetBattleWonFlagOffset(), Flag = BattleWonFlag }
                    }
                },
                new
                {
                    Name = RecruitmentSceneName,
                    Script = RecruitmentScriptName,
                    Setup = new
                    {
                        Map = LenalianPlateauMap,
                        EnemyBattle = PartyUnitsName,
                        SceneUnits = PartyUnitsName
                    },
                    FlagsInScript = new[]
                    {
                        new { At = GetRecruitmentFlagOffset(), Flag = RecruitmentResolvedFlag }
                    }
                }
            },
            Starts = new object[]
            {
                new
                {
                    Place = LenalianPlateauPlace,
                    When = new object[]
                    {
                        new
                        {
                            Variable = StoryProgressVariable,
                            AtLeast = firstAvailableStoryProgress
                        },
                        new
                        {
                            Variable = StoryProgressVariable,
                            AtMost = lastAvailableStoryProgress
                        },
                        new { Flag = RumorReadFlag, Is = 1 },
                        new { Flag = BattleWonFlag, Is = 0 },
                        new { Flag = RecruitmentResolvedFlag, Is = 0 }
                    },
                    Event = BattleEventName,
                    Passing = "Waits"
                }
            }
        };

        var scripts = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [EntryScriptName] = CreateDialogueScript([1, 2, 3, 4], [3, 131, 3, 131]),
            [WonScriptName] = CreateWonScript(),
            [RecruitmentScriptName] = CreateRecruitmentSceneScript()
        };
        var battleFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [BattleFileName] = MilleudaRecruitmentBattleFormation.Create(deathKnightJob.JobId),
            [PartyFileName] = MilleudaRecruitmentPartyFormation.Create(deathKnightJob.JobId)
        };
        var jobFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        if (deathKnightJob.JobDefinitionJson is not null)
        {
            jobFiles[DeathKnightJobConfiguration.JobDefinitionPath] =
                Encoding.UTF8.GetBytes(deathKnightJob.JobDefinitionJson);
        }
        var wordFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [CreateLocalizedWordPath(EntryWordsPath)] = QuestWordFileEncoder.Create(
            [
                new QuestWord(1, "Ramza: Milleuda… You died. Yet here you stand."),
                new QuestWord(2, "Milleuda: I died. I cannot tell you why I have returned. But I know what I fight for. The nobles still call their hunger law. I will not kneel to it."),
                new QuestWord(3, "Ramza: Nor should you have to stand alone."),
                new QuestWord(4, "Milleuda: Do not mistake my cause for an invitation, Ramza Beoulve. I bear the black armor and name of a Death Knight now. If you would stop me, draw your sword.")
            ]),
            [CreateLocalizedWordPath(WonWordsPath)] = QuestWordFileEncoder.Create(
            [
                new QuestWord(5, "Ramza: The battle is over. Come with us."),
                new QuestWord(6, "Milleuda: You would have me fight beside you?"),
                new QuestWord(7, "Ramza: I would have you choose where your blade is turned."),
                new QuestWord(8, "Milleuda: Then I will come. But do not ask me to forget."),
                new QuestWord(9, "Ramza: I would not.")
            ])
        };

        var questJson = JsonSerializer.Serialize(
            manifest,
            new JsonSerializerOptions { WriteIndented = true }) + "\n";
        return new MilleudaRecruitmentQuestPackageFiles(questJson, scripts, battleFiles, wordFiles, jobFiles);
    }

    private static byte[] CreateWonScript()
    {
        var script = new List<byte>();
        AddMilleudaWonDialogueSequence(script, [5, 6, 7, 8, 9], [3, 131, 3, 131, 3]);

        var flagOffset = script.Count + 1;
        script.AddRange([0xB0, 0x00, 0x00, 0x01, 0x00, 0xDB]);
        if (flagOffset != GetBattleWonFlagOffset())
        {
            throw new InvalidOperationException(
                $"The battle-won flag offset {flagOffset} does not match the generated script offset {GetBattleWonFlagOffset()}.");
        }

        return script.ToArray();
    }

    private static void AddMilleudaWonDialogueSequence(
        List<byte> script,
        IReadOnlyList<uint> lineIds,
        IReadOnlyList<ushort> speakerUnits)
    {
        if (lineIds.Count != speakerUnits.Count)
        {
            throw new ArgumentException("Each dialogue line must have a speaker.");
        }

        AddCamera(script, frames: 1);
        AddWaitForCamera(script);
        AddUnitAnimation(script, unit: 131, animation: 2);
        script.AddRange([0x4D, 0x1E]); // Let Milleuda visibly rise.
        AddUnitAnimation(script, unit: 131, animation: 22);
        script.AddRange([0xF1, 0x32, 0x00]); // Keep the existing pause before the first line.
        for (var index = 0; index < lineIds.Count; index++)
        {
            AddCameraFocus(script, speakerUnits[index]);
            AddDialogue(script, lineIds[index], speakerUnits[index]);
        }
    }

    private static byte[] CreateRecruitmentSceneScript()
    {
        var script = new List<byte> { 0xF1, 0x3C, 0x00, 0x78, 0x07, 0x00, 0xE5, 0x38, 0x00, 0xF1, 0x5A, 0x00 };
        var flagOffset = script.Count + 1;
        script.AddRange([0xB0, 0x00, 0x00, 0x01, 0x00, 0xDB]);
        if (flagOffset != GetRecruitmentFlagOffset())
        {
            throw new InvalidOperationException(
                $"The recruitment flag offset {flagOffset} does not match the generated script offset {GetRecruitmentFlagOffset()}.");
        }

        return script.ToArray();
    }

    private static byte[] CreateDialogueScript(
        IReadOnlyList<uint> lineIds,
        IReadOnlyList<ushort> speakerUnits)
    {
        if (lineIds.Count != speakerUnits.Count)
        {
            throw new ArgumentException("Each dialogue line must have a speaker.");
        }

        var script = new List<byte>();
        AddDialogueSequence(script, lineIds, speakerUnits);
        script.Add(0xDB);
        return script.ToArray();
    }

    private static void AddDialogueSequence(
        List<byte> script,
        IReadOnlyList<uint> lineIds,
        IReadOnlyList<ushort> speakerUnits)
    {
        if (lineIds.Count != speakerUnits.Count)
        {
            throw new ArgumentException("Each dialogue line must have a speaker.");
        }

        AddCamera(script, frames: 1);
        AddWaitForCamera(script);
        script.AddRange([0x11, 0x00, 0x00, 0x02, 0x00, 0x00]); // Stand every unit.
        script.AddRange([0x4D, 0x1E]); // Wait 30 frames for the formation.
        script.AddRange([0xF1, 0x32, 0x00]); // Wait 50 frames before the first line.
        for (var index = 0; index < lineIds.Count; index++)
        {
            AddCameraFocus(script, speakerUnits[index]);
            AddDialogue(script, lineIds[index], speakerUnits[index]);
        }
    }

    private static void AddCameraFocus(List<byte> script, ushort unit)
    {
        script.Add(0x1F);
        AddUInt16(script, unit);
        AddUInt16(script, unit);
        script.Add(0);
        AddCamera(script, frames: 32);
        AddWaitForCamera(script);
    }

    private static void AddCamera(List<byte> script, short frames)
    {
        // Map 77 is an 11x11 grid at 112 camera units per tile. Use its center
        // for the initial view; the Focus instruction patches this for speakers.
        short[] values = [616, -76, 616, 302, 512, 0, 4096, frames];
        Span<byte> encoded = stackalloc byte[sizeof(short)];
        script.Add(0x19);
        foreach (var value in values)
        {
            BinaryPrimitives.WriteInt16LittleEndian(encoded, value);
            script.AddRange(encoded.ToArray());
        }
    }

    private static void AddWaitForCamera(List<byte> script)
    {
        script.Add(0xE5);
        script.Add(CameraTask);
        script.Add(0);
    }

    private static void AddUnitAnimation(List<byte> script, ushort unit, ushort animation)
    {
        script.Add(0x11);
        AddUInt16(script, unit);
        AddUInt16(script, animation);
        script.Add(0);
    }

    private static void AddUInt16(List<byte> script, ushort value)
    {
        Span<byte> encoded = stackalloc byte[sizeof(ushort)];
        BinaryPrimitives.WriteUInt16LittleEndian(encoded, value);
        script.AddRange(encoded.ToArray());
    }

    private static void AddDialogue(List<byte> script, uint lineId, ushort speakerUnit)
    {
        script.Add(0x10);
        script.Add(0x10);
        script.Add(BattleSpeechBox);
        var lineIdBytes = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(lineIdBytes, lineId);
        script.AddRange(lineIdBytes);
        script.Add((byte)speakerUnit);
        script.Add((byte)(speakerUnit >> 8));
        script.Add(0);
        script.AddRange([0, 0, 0, 0, 0, 0, 0, 0]);
        script.Add(0xE5);
        script.Add(0x01);
        script.Add(0x00);
    }

    private static int GetRecruitmentFlagOffset()
        => 12 + 1;

    private static int GetBattleWonFlagOffset()
        => 37 + (5 * (6 + 17 + 3 + 21)) + 1;

    private static string CreateLocalizedWordPath(string path)
        => $"FFTIVC/data/enhanced/{path[..^4]}.en.pzd";
}
