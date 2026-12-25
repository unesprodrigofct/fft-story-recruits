using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public static class MilleudaRecruitmentPartyFormation
{
    private const byte RandomLevel = 0xFE;

    public static byte[] Create(byte deathKnightJobId)
    {
        ModStudioCustomJobId.ValidateForBattle(deathKnightJobId, nameof(deathKnightJobId));

        var units = new byte[]?[EntdBattleFileAssembler.UnitCount];
        units[0] = EntdUnitEncoder.CreateUnit(new EntdUnitDefinition(
            UnitId: 131,
            SpriteSet: 129,
            MainJob: deathKnightJobId,
            Level: RandomLevel,
            X: 5,
            Y: 4,
            Facing: 1,
            Palette: 0,
            Team: BattleTeam.Blue,
            HasControl: false,
            AlwaysPresent: true,
            IsMonster: false,
            IsMale: false,
            IsFemale: true)
        {
            UnitName = 75,
            JoinAfterEvent = true,
            PrerequisiteJob = 76 - 74,
            PrerequisiteJobLevel = 1
        });

        return EntdBattleFileAssembler.Assemble(
            units,
            new Dictionary<int, BattleUnitDeployment>());
    }
}
