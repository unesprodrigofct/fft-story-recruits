using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests.Domain;

public sealed class CharacterIdTests
{
    [Fact]
    public void Constructor_preserves_a_valid_key()
    {
        var characterId = new CharacterId("gaffgarion");

        Assert.Equal("gaffgarion", characterId.Value);
    }

    [Fact]
    public void Constructor_rejects_null()
    {
        Assert.ThrowsAny<ArgumentException>(() => new CharacterId(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_rejects_empty_or_whitespace(string value)
    {
        Assert.ThrowsAny<ArgumentException>(() => new CharacterId(value));
    }

    [Fact]
    public void Equality_is_case_sensitive()
    {
        var lowercase = new CharacterId("delita");
        var uppercase = new CharacterId("Delita");

        Assert.NotEqual(lowercase, uppercase);
    }
}
