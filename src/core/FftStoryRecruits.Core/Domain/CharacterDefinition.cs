namespace FftStoryRecruits.Core.Domain;

public sealed record CharacterDefinition
{
    public CharacterId Id { get; }

    public CharacterDefinition(CharacterId id)
    {
        ArgumentNullException.ThrowIfNull(id);
        Id = id;
    }
}
