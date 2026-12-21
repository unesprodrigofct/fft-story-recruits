using FftStoryRecruits.Adapters.Memory;
using Xunit;

namespace FftStoryRecruits.Adapters.Tests;

public sealed class UniqueSignatureScannerTests
{
    [Fact]
    public void FindsSingleSignatureMatchInExecutableSections()
    {
        var sections = new[]
        {
            new byte[] { 0x00, 0x48, 0x8B, 0x11, 0x00 },
            new byte[] { 0xFF, 0x00 }
        };
        var pattern = MaskedBytePattern.Parse("48 8B ??");

        var match = UniqueSignatureScanner.Find(sections, pattern);

        Assert.Equal(new SignatureMatch(0, 1), match);
    }

    [Fact]
    public void FailsClosedWhenSignatureIsAbsent()
    {
        var sections = new[] { new byte[] { 0x00, 0x48, 0x8B, 0x12 } };
        var pattern = MaskedBytePattern.Parse("48 8B 11");

        Assert.Throws<SignatureNotFoundException>(() => UniqueSignatureScanner.Find(sections, pattern));
    }

    [Fact]
    public void FailsClosedWhenSignatureMatchesMoreThanOnce()
    {
        var sections = new[] { new byte[] { 0x48, 0x8B, 0x11, 0x00, 0x48, 0x8B, 0x11 } };
        var pattern = MaskedBytePattern.Parse("48 8B 11");

        Assert.Throws<AmbiguousSignatureException>(() => UniqueSignatureScanner.Find(sections, pattern));
    }

    [Fact]
    public void ResolvesSignedRipRelativeDisplacement()
    {
        var target = RipRelativeAddress.Resolve(instructionAddress: 0x1000, displacement: -0x20, instructionLength: 7);

        Assert.Equal(0xFE7, target);
    }
}
