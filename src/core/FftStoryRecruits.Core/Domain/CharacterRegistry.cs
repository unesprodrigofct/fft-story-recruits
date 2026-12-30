using System.Collections.ObjectModel;

namespace FftStoryRecruits.Core.Domain;

public enum RegistrationOutcome
{
    Added,
    Duplicate
}

public sealed class CharacterRegistry
{
    private readonly List<CharacterDefinition> _entries = [];

    public IReadOnlyList<CharacterDefinition> Entries { get; }

    public CharacterRegistry()
    {
        Entries = new ReadOnlyCollection<CharacterDefinition>(_entries);
    }

    public RegistrationOutcome Register(CharacterDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (_entries.Any(entry => entry.Id == definition.Id))
        {
            return RegistrationOutcome.Duplicate;
        }

        _entries.Add(definition);
        return RegistrationOutcome.Added;
    }
}
