using FftStoryRecruits.Core.Domain;

namespace FftStoryRecruits.Adapters.ModStudio;

public static class EntdUnitEncoder
{
    public const int UnitSize = 40;

    private const int TeamAndControlOffset = 24;
    private const byte TeamMask = 0x30;
    private const int TeamShift = 4;
    private const byte ControlMask = 0x08;
    private const byte AlwaysPresentMask = 0x80;
    private const int MonsterFlagsOffset = 1;
    private const byte MaleMask = 0x80;
    private const byte FemaleMask = 0x40;
    private const byte MonsterMask = 0x20;
    private const byte JoinAfterEventMask = 0x10;
    private const byte LoadFormationMask = 0x08;
    private const byte SaveFormationMask = 0x01;

    public static byte[] CreateUnit(EntdUnitDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (definition.UnitId is 0 or byte.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(definition),
                "An occupied ENTD unit must have an ID from 1 through 254.");
        }

        if (definition.SpriteSet is 0 or > 130)
        {
            throw new ArgumentOutOfRangeException(
                nameof(definition),
                "A sprite set must be from 1 through 130.");
        }

        if (definition.Level is 0 or > 130 && definition.Level != byte.MaxValue - 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(definition),
                "A level must be from 1 through 130 or the random sentinel 254.");
        }

        if (definition.PrerequisiteJob > 19)
        {
            throw new ArgumentOutOfRangeException(
                nameof(definition),
                "A prerequisite generic job must be from 0 through 19.");
        }

        if (definition.PrerequisiteJobLevel > 8)
        {
            throw new ArgumentOutOfRangeException(
                nameof(definition),
                "A prerequisite job level must be from 0 through 8.");
        }

        if (definition.X > 15)
        {
            throw new ArgumentOutOfRangeException(nameof(definition), "The X coordinate must be from 0 through 15.");
        }

        if (definition.Y > 17)
        {
            throw new ArgumentOutOfRangeException(nameof(definition), "The Y coordinate must be from 0 through 17.");
        }

        if (definition.Facing > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(definition), "Facing must be from 0 through 3.");
        }

        if (!Enum.IsDefined(definition.Team))
        {
            throw new ArgumentOutOfRangeException(nameof(definition), "The battle team is not supported.");
        }

        if (definition.IsMale && definition.IsFemale)
        {
            throw new ArgumentException("An ENTD unit cannot be both male and female.", nameof(definition));
        }

        var encoded = new byte[UnitSize];
        encoded[0] = definition.SpriteSet;
        encoded[MonsterFlagsOffset] = (byte)(
            (definition.IsMale ? MaleMask : 0)
            | (definition.IsFemale ? FemaleMask : 0)
            | (definition.IsMonster ? MonsterMask : 0)
            | (definition.JoinAfterEvent ? JoinAfterEventMask : 0)
            | (definition.LoadFormation ? LoadFormationMask : 0)
            | (definition.SaveFormation ? SaveFormationMask : 0));
        encoded[2] = definition.UnitName;
        encoded[3] = definition.Level;
        encoded[4] = byte.MaxValue - 1;
        encoded[5] = byte.MaxValue - 1;
        encoded[6] = byte.MaxValue - 1;
        encoded[7] = byte.MaxValue - 1;
        encoded[8] = definition.PrerequisiteJob;
        encoded[9] = definition.PrerequisiteJobLevel;
        encoded[10] = definition.MainJob;
        encoded[11] = definition.SecondaryCommand;
        encoded[12] = byte.MaxValue - 1;
        encoded[13] = 1;
        encoded[14] = byte.MaxValue - 1;
        encoded[15] = 1;
        encoded[16] = byte.MaxValue - 1;
        encoded[17] = 1;
        encoded[18] = byte.MaxValue - 1;
        encoded[19] = byte.MaxValue - 1;
        encoded[20] = byte.MaxValue - 1;
        encoded[21] = byte.MaxValue - 1;
        encoded[22] = byte.MaxValue - 1;
        encoded[23] = definition.Palette;
        encoded[TeamAndControlOffset] = (byte)(
            (definition.AlwaysPresent ? AlwaysPresentMask : 0)
            | ((byte)definition.Team << TeamShift)
            | (definition.HasControl ? ControlMask : 0));
        encoded[25] = definition.X;
        encoded[26] = definition.Y;
        encoded[27] = definition.Facing;
        encoded[28] = byte.MaxValue - 1;
        encoded[29] = definition.PrimaryCommand;
        encoded[32] = definition.UnitId;

        return encoded;
    }

    public static byte[] ApplyDeployment(
        ReadOnlySpan<byte> source,
        BattleUnitDeployment deployment)
    {
        if (source.Length != UnitSize)
        {
            throw new ArgumentException(
                $"An ENTD unit slot must contain exactly {UnitSize} bytes.",
                nameof(source));
        }

        if (!Enum.IsDefined(deployment.Team))
        {
            throw new ArgumentOutOfRangeException(nameof(deployment), "The battle team is not supported.");
        }

        var encoded = source.ToArray();
        var teamAndControl = (byte)(deployment.Team switch
        {
            BattleTeam.Blue => 0,
            BattleTeam.Red => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(deployment), "The battle team is not supported.")
        });

        encoded[TeamAndControlOffset] = (byte)(
            (encoded[TeamAndControlOffset] & ~(TeamMask | ControlMask))
            | (teamAndControl << TeamShift)
            | (deployment.HasControl ? ControlMask : 0));

        return encoded;
    }
}
