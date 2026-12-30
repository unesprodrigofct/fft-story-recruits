using FftStoryRecruits.Core.Domain;
using Xunit;

namespace FftStoryRecruits.Core.Tests.Domain;

public sealed class CharacterRegistryTests
{
    [Fact]
    public void CharacterDefinition_rejects_a_null_identity()
    {
        Assert.Throws<ArgumentNullException>(() => new CharacterDefinition(null!));
    }

    [Fact]
    public void Register_appends_unique_character_ids_in_order()
    {
        var registry = new CharacterRegistry();

        var first = registry.Register(new CharacterDefinition(new CharacterId("gaffgarion")));
        var second = registry.Register(new CharacterDefinition(new CharacterId("delita")));

        Assert.Equal(RegistrationOutcome.Added, first);
        Assert.Equal(RegistrationOutcome.Added, second);
        Assert.Equal(new[] { "gaffgarion", "delita" }, registry.Entries.Select(entry => entry.Id.Value));
    }

    [Fact]
    public void Register_duplicate_returns_duplicate_without_mutating_entries()
    {
        var registry = new CharacterRegistry();
        registry.Register(new CharacterDefinition(new CharacterId("gaffgarion")));
        registry.Register(new CharacterDefinition(new CharacterId("delita")));
        var originalEntries = registry.Entries.ToArray();

        var result = registry.Register(new CharacterDefinition(new CharacterId("gaffgarion")));

        Assert.Equal(RegistrationOutcome.Duplicate, result);
        Assert.Equal(originalEntries, registry.Entries);
    }

    [Fact]
    public void Entries_cannot_be_mutated_through_the_read_only_view()
    {
        var registry = new CharacterRegistry();
        registry.Register(new CharacterDefinition(new CharacterId("gaffgarion")));
        var entries = Assert.IsAssignableFrom<IList<CharacterDefinition>>(registry.Entries);

        Assert.Throws<NotSupportedException>(() =>
            entries.Add(new CharacterDefinition(new CharacterId("delita"))));
    }
}
