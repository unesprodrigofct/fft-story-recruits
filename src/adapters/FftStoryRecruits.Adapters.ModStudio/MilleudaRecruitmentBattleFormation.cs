using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public static class MilleudaRecruitmentBattleFormation
{
    // Palette colors remain provisional because no verified source palette
    // currently identifies the requested gray outfit indices.
    private const byte MilleudaPaletteCandidate = 3;
    private const byte SoldierPaletteCandidate = 4;
    private const byte RandomLevel = 0xFE;
    private const byte SoldierCharacterLevel = 6;
    /// <summary>
    /// Creates the formation using the custom job ID allocated by Mod Studio.
    /// The ID is an input because the framework owns its persistent allocation.
    /// </summary>
    public static byte[] Create(byte deathKnightJobId)
    {
        ModStudioCustomJobId.ValidateForBattle(deathKnightJobId, nameof(deathKnightJobId));

        var units = new byte[]?[EntdBattleFileAssembler.UnitCount];
        units[0] = CreateUnit(
            unitId: 131,
            spriteSet: 129,
            mainJob: deathKnightJobId,
            x: 7,
            y: 3,
            palette: MilleudaPaletteCandidate,
            isFemale: true,
            joinAfterEvent: false,
            prerequisiteJob: 76 - 74,
            prerequisiteJobLevel: 4,
            unitName: 75);

        byte[] soldierIds = [128, 129, 132, 133, 134, 135];
        byte[] soldierJobs = [76, 76, 76, 80, 80, 83];
        byte[] soldierXs = [5, 6, 7, 8, 5, 8];
        byte[] soldierYs = [2, 2, 2, 2, 4, 3];

        for (var index = 0; index < soldierIds.Length; index++)
        {
            units[index + 1] = CreateUnit(
                unitId: soldierIds[index],
                spriteSet: 128,
                mainJob: soldierJobs[index],
                x: soldierXs[index],
                y: soldierYs[index],
                palette: SoldierPaletteCandidate,
                isFemale: false,
                joinAfterEvent: false,
                prerequisiteJob: (byte)(soldierJobs[index] - 74),
                prerequisiteJobLevel: 6,
                secondaryCommand: 0xFE,
                level: SoldierCharacterLevel);
        }

        return EntdBattleFileAssembler.Assemble(
            units,
            new Dictionary<int, BattleUnitDeployment>());
    }

    private static byte[] CreateUnit(
        byte unitId,
        byte spriteSet,
        byte mainJob,
        byte x,
        byte y,
        byte palette,
        bool isFemale,
        bool joinAfterEvent,
        byte prerequisiteJob = 0,
        byte prerequisiteJobLevel = 0,
        byte secondaryCommand = 0,
        byte unitName = byte.MaxValue,
        byte level = RandomLevel)
        => EntdUnitEncoder.CreateUnit(new EntdUnitDefinition(
            UnitId: unitId,
            SpriteSet: spriteSet,
            MainJob: mainJob,
            Level: level,
            X: x,
            Y: y,
            Facing: 1,
            Palette: palette,
            Team: BattleTeam.Red,
            HasControl: false,
            AlwaysPresent: true,
            IsMonster: false,
            IsMale: !isFemale,
            IsFemale: isFemale)
        {
            UnitName = unitName,
            JoinAfterEvent = joinAfterEvent,
            PrerequisiteJob = prerequisiteJob,
            PrerequisiteJobLevel = prerequisiteJobLevel,
            SecondaryCommand = secondaryCommand
        });
}
