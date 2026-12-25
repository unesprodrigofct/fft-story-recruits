using System.Buffers.Binary;
using System.Text;

namespace FftStoryRecruits.Adapters.ModStudio;

public sealed record QuestWord(uint Id, string Text);

public static class QuestWordFileEncoder
{
    private const int ArrayOffset = 0x30;
    private const int EntrySize = 0x20;

    public static byte[] Create(IReadOnlyList<QuestWord> words)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (words.Count == 0)
        {
            throw new ArgumentException("A quest word file must contain at least one line.", nameof(words));
        }

        if (words.Any(word => word is null || word.Text is null))
        {
            throw new ArgumentException("Quest word lines and text must not be null.", nameof(words));
        }

        if (words.Select(word => word.Id).Distinct().Count() != words.Count)
        {
            throw new ArgumentException("Quest word line IDs must be unique.", nameof(words));
        }

        var header = new byte[ArrayOffset];
        "PZDF"u8.CopyTo(header);
        BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(4), 2);
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(0x20), ArrayOffset);
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(0x24), words.Count);

        var entries = new byte[words.Count * EntrySize];
        var textPool = new List<byte>();
        var textPoolStart = ArrayOffset + entries.Length;
        for (var index = 0; index < words.Count; index++)
        {
            var word = words[index];
            var entryOffset = ArrayOffset + index * EntrySize;
            var entry = entries.AsSpan(index * EntrySize, EntrySize);

            BinaryPrimitives.WriteUInt32LittleEndian(entry, word.Id);
            var lineBytes = Encoding.UTF8.GetBytes(word.Text);
            var lineOffset = textPoolStart + textPool.Count;
            BinaryPrimitives.WriteInt32LittleEndian(entry[4..], lineOffset - entryOffset);
            textPool.AddRange(lineBytes);
            textPool.Add(0);

            var emptyStringOffset = textPoolStart + textPool.Count;
            textPool.Add(0);
            BinaryPrimitives.WriteInt32LittleEndian(entry[0x10..], emptyStringOffset - entryOffset);
            BinaryPrimitives.WriteInt32LittleEndian(entry[0x18..], emptyStringOffset - entryOffset);
        }

        var result = new byte[header.Length + entries.Length + textPool.Count];
        header.CopyTo(result, 0);
        entries.CopyTo(result, header.Length);
        textPool.CopyTo(result, header.Length + entries.Length);
        return result;
    }
}
