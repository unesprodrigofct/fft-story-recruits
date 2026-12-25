using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public static class WiegrafQuestBattleFormation
{
    /// <summary>
    /// Creates the formation using the same Mod Studio-allocated Death Knight
    /// job ID used by Milleuda's recruitment package.
    /// </summary>
    public static byte[] Create(byte deathKnightJobId)
    {
        ModStudioCustomJobId.ValidateForBattle(deathKnightJobId, nameof(deathKnightJobId));

        var units = new byte[]?[EntdBattleFileAssembler.UnitCount];
        units[0] = CreateUnit(
            unitId: 3,
            spriteSet: 3,
            mainJob: 3,
            level: 0xFE,
            x: 3,
            y: 11,
            facing: 3,
            palette: 0,
            BattleTeam.Blue,
            hasControl: true,
            isMonster: false,
            isMale: true,
            isFemale: false);
        units[1] = CreateUnit(
            unitId: 131,
            spriteSet: 129,
            mainJob: deathKnightJobId,
            level: 0xFE,
            x: 3,
            y: 8,
            facing: 3,
            palette: 4,
            BattleTeam.Blue,
            hasControl: true,
            isMonster: false,
            isMale: false,
            isFemale: true,
            loadFormation: true,
            saveFormation: true);
        units[2] = CreateUnit(
            unitId: 40,
            spriteSet: 32,
            mainJob: 32,
            level: 28,
            x: 7,
            y: 9,
            facing: 3,
            palette: 4,
            BattleTeam.Blue,
            hasControl: false,
            isMonster: false,
            isMale: true,
            isFemale: false,
            joinAfterEvent: true,
            primaryCommand: 34);

        byte[] archaeodaemonLevels = [28, 29, 27, 28];
        byte[] archaeodaemonIds = [128, 129, 132, 133];
        byte[] archaeodaemonXs = [10, 11, 10, 11];
        byte[] archaeodaemonYs = [3, 6, 10, 13];
        for (var index = 0; index < archaeodaemonIds.Length; index++)
        {
            units[index + 3] = CreateUnit(
                unitId: archaeodaemonIds[index],
                spriteSet: 130,
                mainJob: 153,
                level: archaeodaemonLevels[index],
                x: archaeodaemonXs[index],
                y: archaeodaemonYs[index],
                facing: 1,
                palette: 4,
                BattleTeam.Red,
                hasControl: false,
                isMonster: true,
                isMale: false,
                isFemale: false);
        }

        return EntdBattleFileAssembler.Assemble(
            units,
            new Dictionary<int, BattleUnitDeployment>());
    }

    private static byte[] CreateUnit(
        byte unitId,
        byte spriteSet,
        byte mainJob,
        byte level,
        byte x,
        byte y,
        byte facing,
        byte palette,
        BattleTeam team,
        bool hasControl,
        bool isMonster,
        bool isMale,
        bool isFemale,
        bool joinAfterEvent = false,
        bool loadFormation = false,
        bool saveFormation = false,
        byte primaryCommand = byte.MaxValue)
        => EntdUnitEncoder.CreateUnit(new EntdUnitDefinition(
            unitId,
            spriteSet,
            mainJob,
            level,
            x,
            y,
            facing,
            palette,
            team,
            hasControl,
            AlwaysPresent: true,
            isMonster,
            isMale,
            isFemale)
        {
            JoinAfterEvent = joinAfterEvent,
            LoadFormation = loadFormation,
            SaveFormation = saveFormation,
            PrimaryCommand = primaryCommand
        });
}
