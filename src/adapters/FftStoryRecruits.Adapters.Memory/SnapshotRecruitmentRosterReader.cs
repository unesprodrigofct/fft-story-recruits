using FftStoryRecruits.Core.Domain;
using FftStoryRecruits.Core.Ports;

namespace FftStoryRecruits.Adapters.Memory;

public sealed class SnapshotRecruitmentRosterReader : IRecruitmentRosterReader
{
    private readonly Func<byte[]> _readSnapshot;
    private readonly IReadOnlyDictionary<StoryCharacter, IReadOnlyCollection<byte>> _verifiedIdentities;

    public SnapshotRecruitmentRosterReader(
        Func<byte[]> readSnapshot,
        IReadOnlyDictionary<StoryCharacter, IReadOnlyCollection<byte>> verifiedIdentities)
    {
        ArgumentNullException.ThrowIfNull(readSnapshot);
        ArgumentNullException.ThrowIfNull(verifiedIdentities);

        _readSnapshot = readSnapshot;
        _verifiedIdentities = verifiedIdentities;
    }

    public IReadOnlyDictionary<StoryCharacter, RosterMembership> ReadMemberships()
    {
        var snapshot = PersistentRosterSnapshot.Parse(_readSnapshot());
        var memberships = new Dictionary<StoryCharacter, RosterMembership>();

        foreach (var character in Enum.GetValues<StoryCharacter>())
        {
            if (!_verifiedIdentities.TryGetValue(character, out var identities) || identities.Count == 0)
            {
                memberships[character] = RosterMembership.Unknown;
                continue;
            }

            var isPresent = snapshot.Slots.Any(slot =>
                slot.IsOccupied && identities.Contains(slot.Identity));
            memberships[character] = isPresent
                ? RosterMembership.Ambiguous
                : RosterMembership.NotRecruited;
        }

        return memberships;
    }
}
