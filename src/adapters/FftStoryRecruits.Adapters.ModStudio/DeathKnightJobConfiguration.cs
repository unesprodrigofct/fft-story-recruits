using System.Text.Json;

namespace FftStoryRecruits.Adapters.ModStudio;

public sealed class DeathKnightJobConfiguration
{
    public const byte WotlDeathKnightJobId = 165;
    public const string JobDefinitionPath = "ModStudioJobs/Death Knight/job.json";

    private DeathKnightJobConfiguration(byte jobId, string? jobDefinitionJson)
    {
        JobId = jobId;
        JobDefinitionJson = jobDefinitionJson;
    }

    public byte JobId { get; }
    public string? JobDefinitionJson { get; }

    public static DeathKnightJobConfiguration UseWotlRestoration()
        => new(WotlDeathKnightJobId, null);

    public static DeathKnightJobConfiguration CreateStandalone(byte allocatedJobId)
    {
        ModStudioCustomJobId.Validate(allocatedJobId, nameof(allocatedJobId));

        var definition = new
        {
            Format = "Mod Studio job",
            Version = 2,
            Name = "Death Knight",
            Like = 76,
            Record = FellKnightRecord.Select(value => (int)value).ToArray(),
            Words = new
            {
                Name = "Death Knight",
                Description = "A knight who wields the Fell Sword."
            },
            Skillset = new
            {
                Like = 7,
                Actions = new[] { 165, 164 },
                Others = new[] { 436, 460, 478, 479, 463, 486 },
                Words = new
                {
                    Name = "Fell Sword",
                    Description = "Dark sword techniques that drain foes' life and strength."
                }
            },
            Look = new
            {
                Like = 76,
                Colors = new
                {
                    Woman = CreateWomanPalettes()
                }
            }
        };

        return new DeathKnightJobConfiguration(
            allocatedJobId,
            JsonSerializer.Serialize(definition, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }

    private static readonly byte[] FellKnightRecord =
    [
        0, 0, 0, 0, 0, 0, 0, 0, 0,
        152, 0, 27, 63, 16,
        11, 150, 11, 100, 100, 120, 50, 100, 50, 90,
        3, 3, 15,
        0, 0, 0, 0, 0,
        0, 196, 24, 0, 32,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0
    ];

    private static readonly string[] DeathKnightPlayerWomanPalette =
    [
        "#000000", "#292921", "#E7E7DE",
        "#26282D", "#303238", "#3A3C43", "#474950",
        "#282A30", "#35373E", "#45474E", "#55575E",
        "#9C6339", "#E78C4A", "#6B4A21", "#CE844A", "#EFC68C"
    ];

    private static string[][] CreateWomanPalettes()
        => Enumerable.Range(0, 5)
            .Select(_ => (string[])DeathKnightPlayerWomanPalette.Clone())
            .ToArray();
}
