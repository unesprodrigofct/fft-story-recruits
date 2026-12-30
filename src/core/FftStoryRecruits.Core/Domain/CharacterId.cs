namespace FftStoryRecruits.Core.Domain;

public sealed record CharacterId
{
    public string Value { get; }

    public CharacterId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }
}
