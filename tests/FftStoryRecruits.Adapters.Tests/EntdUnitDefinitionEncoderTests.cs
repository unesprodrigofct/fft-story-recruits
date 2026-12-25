using System.Reflection;
using FftStoryRecruits.Adapters.ModStudio;
using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class EntdUnitDefinitionEncoderTests
{
    [Fact]
    public void CreateUnitWritesDefinitionFieldsAndVerifiedDefaults()
    {
        var (definitionType, createMethod) = GetFactory();
        var definition = Activator.CreateInstance(
            definitionType,
            (byte)40,
            (byte)40,
            (byte)40,
            (byte)30,
            (byte)4,
            (byte)6,
            (byte)2,
            (byte)4,
            BattleTeam.Blue,
            true,
            true,
            false,
            true,
            false);

        var encoded = Assert.IsType<byte[]>(createMethod.Invoke(null, [definition]));

        Assert.Equal(EntdUnitEncoder.UnitSize, encoded.Length);
        Assert.Equal((byte)40, encoded[0]);
        Assert.Equal((byte)0x80, encoded[1]);
        Assert.Equal((byte)0xFF, encoded[2]);
        Assert.Equal((byte)30, encoded[3]);
        Assert.Equal(new byte[] { 0xFE, 0xFE, 0xFE, 0xFE }, encoded[4..8]);
        Assert.Equal((byte)40, encoded[10]);
        Assert.Equal(new byte[] { 0xFE, 0x01, 0xFE, 0x01, 0xFE, 0x01 }, encoded[12..18]);
        Assert.All(encoded[18..23], value => Assert.Equal((byte)0xFE, value));
        Assert.Equal((byte)4, encoded[23]);
        Assert.Equal((byte)0x88, encoded[24]);
        Assert.Equal((byte)4, encoded[25]);
        Assert.Equal((byte)6, encoded[26]);
        Assert.Equal((byte)2, encoded[27]);
        Assert.Equal((byte)0xFE, encoded[28]);
        Assert.Equal((byte)0xFF, encoded[29]);
        Assert.Equal((byte)40, encoded[32]);
    }

    [Theory]
    [InlineData(0, 40, 40, 30, 4, 6, 2, 0, false, false, false)]
    [InlineData(255, 40, 40, 30, 4, 6, 2, 0, false, false, false)]
    [InlineData(40, 0, 40, 30, 4, 6, 2, 0, false, false, false)]
    [InlineData(40, 131, 40, 30, 4, 6, 2, 0, false, false, false)]
    [InlineData(40, 40, 40, 0, 4, 6, 2, 0, false, false, false)]
    [InlineData(40, 40, 40, 131, 4, 6, 2, 0, false, false, false)]
    [InlineData(40, 40, 40, 30, 16, 6, 2, 0, false, false, false)]
    [InlineData(40, 40, 40, 30, 4, 18, 2, 0, false, false, false)]
    [InlineData(40, 40, 40, 30, 4, 6, 4, 0, false, false, false)]
    [InlineData(40, 40, 40, 30, 4, 6, 2, 2, false, false, false)]
    [InlineData(40, 40, 40, 30, 4, 6, 2, 0, true, true, false)]
    public void CreateUnitRejectsInvalidDefinitionValues(
        int unitId,
        int spriteSet,
        int mainJob,
        int level,
        int x,
        int y,
        int facing,
        int team,
        bool isMale,
        bool isFemale,
        bool isMonster)
    {
        var (definitionType, createMethod) = GetFactory();
        var definition = Activator.CreateInstance(
            definitionType,
            (byte)unitId,
            (byte)spriteSet,
            (byte)mainJob,
            (byte)level,
            (byte)x,
            (byte)y,
            (byte)facing,
            (byte)0,
            (BattleTeam)team,
            false,
            true,
            isMonster,
            isMale,
            isFemale);

        var exception = Assert.Throws<TargetInvocationException>(
            () => createMethod.Invoke(null, [definition]));

        Assert.IsAssignableFrom<ArgumentException>(exception.InnerException);
    }

    private static (Type DefinitionType, MethodInfo CreateMethod) GetFactory()
    {
        var definitionType = typeof(EntdUnitEncoder).Assembly.GetType(
            "FftStoryRecruits.Adapters.ModStudio.EntdUnitDefinition");
        Assert.NotNull(definitionType);

        var createMethod = typeof(EntdUnitEncoder).GetMethod(
            "CreateUnit",
            BindingFlags.Public | BindingFlags.Static,
            [definitionType]);
        Assert.NotNull(createMethod);

        return (definitionType, createMethod);
    }
}
