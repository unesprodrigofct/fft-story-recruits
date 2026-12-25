using System.Text.Json;
using FftStoryRecruits.Adapters.ModStudio;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class DeathKnightJobConfigurationTests
{
    [Fact]
    public void WotlModeUsesJob165WithoutBundlingAReplacement()
    {
        var job = DeathKnightJobConfiguration.UseWotlRestoration();

        Assert.Equal((byte)165, job.JobId);
        Assert.Null(job.JobDefinitionJson);
    }

    [Fact]
    public void StandaloneModeBundlesEquivalentModStudioJobAtAllocatedId()
    {
        var job = DeathKnightJobConfiguration.CreateStandalone(142);

        Assert.Equal((byte)142, job.JobId);
        Assert.NotNull(job.JobDefinitionJson);
        using var document = JsonDocument.Parse(job.JobDefinitionJson);
        var root = document.RootElement;
        Assert.Equal("Mod Studio job", root.GetProperty("Format").GetString());
        Assert.Equal(2, root.GetProperty("Version").GetInt32());
        Assert.Equal("Death Knight", root.GetProperty("Name").GetString());
        Assert.Equal(
            new[]
            {
                0, 0, 0, 0, 0, 0, 0, 0, 0,
                152, 0, 27, 63, 16,
                11, 150, 11, 100, 100, 120, 50, 100, 50, 90,
                3, 3, 15,
                0, 0, 0, 0, 0,
                0, 196, 24, 0, 32,
                0, 0, 0, 0, 0,
                0, 0, 0, 0,
                0, 0, 0
            },
            root.GetProperty("Record").EnumerateArray().Select(value => value.GetInt32()));
        Assert.Equal(new[] { 165, 164 }, root.GetProperty("Skillset").GetProperty("Actions")
            .EnumerateArray().Select(value => value.GetInt32()));
        Assert.Equal(new[] { 436, 460, 478, 479, 463, 486 }, root.GetProperty("Skillset").GetProperty("Others")
            .EnumerateArray().Select(value => value.GetInt32()));
    }

    [Fact]
    public void StandaloneModeAcceptsTheFrameworkIdAllocatedToTheFollowupTestMod()
    {
        var job = DeathKnightJobConfiguration.CreateStandalone(174);

        Assert.Equal((byte)174, job.JobId);
        Assert.NotNull(job.JobDefinitionJson);
    }

    [Fact]
    public void StandaloneDeathKnightAddsKnightEquipmentAndKeepsFellSwordSkillset()
    {
        var job = DeathKnightJobConfiguration.CreateStandalone(159);
        using var document = JsonDocument.Parse(job.JobDefinitionJson!);
        var root = document.RootElement;
        var record = root.GetProperty("Record").EnumerateArray()
            .Select(value => (byte)value.GetInt32()).ToArray();

        // Mod Studio stores the 40 equipment categories MSB-first from record byte 9.
        foreach (var categoryIndex in new[] { 0, 3, 4, 19, 20, 23, 26, 27, 28, 29, 30, 31, 35 })
        {
            var mask = 1 << (7 - (categoryIndex % 8));
            Assert.NotEqual((byte)0, (byte)(record[9 + (categoryIndex / 8)] & mask));
        }

        Assert.Equal(new[] { 165, 164 }, root.GetProperty("Skillset").GetProperty("Actions")
            .EnumerateArray().Select(value => value.GetInt32()));
        Assert.Equal(new[] { 436, 460, 478, 479, 463, 486 },
            root.GetProperty("Skillset").GetProperty("Others").EnumerateArray().Select(value => value.GetInt32()));
    }

    [Fact]
    public void StandaloneDeathKnightUsesDarkGrayPaletteForEveryTeamAndPreservesKnightHairAndSkinColors()
    {
        var job = DeathKnightJobConfiguration.CreateStandalone(159);
        using var document = JsonDocument.Parse(job.JobDefinitionJson!);
        var palettes = document.RootElement.GetProperty("Look").GetProperty("Colors")
            .GetProperty("Woman").EnumerateArray().ToArray();

        Assert.Equal(76, document.RootElement.GetProperty("Look").GetProperty("Like").GetInt32());
        Assert.Equal(5, palettes.Length);
        var expectedPalette = new[]
        {
            "#000000", "#292921", "#E7E7DE",
            "#26282D", "#303238", "#3A3C43", "#474950",
            "#282A30", "#35373E", "#45474E", "#55575E",
            "#9C6339", "#E78C4A", "#6B4A21", "#CE844A", "#EFC68C"
        };
        foreach (var palette in palettes)
        {
            Assert.Equal(expectedPalette, palette.EnumerateArray()
                .Select(color => color.GetString()));
        }
    }
}
