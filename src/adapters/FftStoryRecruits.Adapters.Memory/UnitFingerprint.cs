namespace FftStoryRecruits.Adapters.Memory;

public readonly record struct UnitFingerprint(
    byte SexBits,
    byte BirthdayFirst,
    byte BirthdaySecond,
    ushort NameNumber);
