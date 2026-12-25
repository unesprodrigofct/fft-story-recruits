namespace FftStoryRecruits.Adapters.Memory;

public static class RipRelativeAddress
{
    public static long Resolve(long instructionAddress, int displacement, int instructionLength)
    {
        if (instructionLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(instructionLength));
        }

        return checked(instructionAddress + instructionLength + displacement);
    }
}
