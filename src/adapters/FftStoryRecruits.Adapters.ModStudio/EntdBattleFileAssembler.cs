using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public static class EntdBattleFileAssembler
{
    public const int UnitCount = 16;

    public static byte[] Assemble(
        IReadOnlyList<byte[]?> unitSlots,
        IReadOnlyDictionary<int, BattleUnitDeployment> deployments)
    {
        ArgumentNullException.ThrowIfNull(unitSlots);
        ArgumentNullException.ThrowIfNull(deployments);

        if (unitSlots.Count != UnitCount)
        {
            throw new ArgumentException(
                $"An ENTD battle must contain exactly {UnitCount} unit slots.",
                nameof(unitSlots));
        }

        var battle = new byte[UnitCount * EntdUnitEncoder.UnitSize];
        for (var index = 0; index < UnitCount; index++)
        {
            var slot = unitSlots[index];
            if (slot is null)
            {
                continue;
            }

            if (slot.Length != EntdUnitEncoder.UnitSize)
            {
                throw new ArgumentException(
                    $"Unit slot {index + 1} must contain exactly {EntdUnitEncoder.UnitSize} bytes.",
                    nameof(unitSlots));
            }

            slot.CopyTo(battle, index * EntdUnitEncoder.UnitSize);
        }

        foreach (var (oneBasedSlot, deployment) in deployments)
        {
            if (oneBasedSlot is < 1 or > UnitCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deployments),
                    oneBasedSlot,
                    $"A deployment slot must be between 1 and {UnitCount}.");
            }

            var index = oneBasedSlot - 1;
            var source = unitSlots[index];
            if (source is null)
            {
                throw new ArgumentException(
                    $"Deployment slot {oneBasedSlot} has no unit data.",
                    nameof(deployments));
            }
            if (source[0] == 0)
            {
                throw new ArgumentException(
                    $"Deployment slot {oneBasedSlot} has an empty sprite set.",
                    nameof(deployments));
            }

            var encoded = EntdUnitEncoder.ApplyDeployment(source, deployment);
            encoded.CopyTo(battle, index * EntdUnitEncoder.UnitSize);
        }

        return battle;
    }
}
