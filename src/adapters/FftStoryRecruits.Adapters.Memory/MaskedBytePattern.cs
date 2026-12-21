namespace FftStoryRecruits.Adapters.Memory;

public sealed class MaskedBytePattern
{
    private readonly byte[] _bytes;
    private readonly bool[] _significant;

    private MaskedBytePattern(byte[] bytes, bool[] significant)
    {
        _bytes = bytes;
        _significant = significant;
    }

    public int Length => _bytes.Length;

    public static MaskedBytePattern Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var tokens = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
        {
            throw new FormatException("A signature pattern cannot be empty.");
        }

        var bytes = new byte[tokens.Length];
        var significant = new bool[tokens.Length];
        for (var index = 0; index < tokens.Length; index++)
        {
            if (tokens[index] == "??")
            {
                continue;
            }

            if (!byte.TryParse(tokens[index], System.Globalization.NumberStyles.HexNumber, null, out bytes[index]))
            {
                throw new FormatException($"Invalid signature byte '{tokens[index]}'.");
            }

            significant[index] = true;
        }

        return new MaskedBytePattern(bytes, significant);
    }

    internal bool Matches(ReadOnlySpan<byte> candidate)
    {
        if (candidate.Length < Length)
        {
            return false;
        }

        for (var index = 0; index < Length; index++)
        {
            if (_significant[index] && candidate[index] != _bytes[index])
            {
                return false;
            }
        }

        return true;
    }
}
