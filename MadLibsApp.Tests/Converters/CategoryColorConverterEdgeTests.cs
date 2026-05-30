using MadLibsApp.Converters;
using Microsoft.Maui.Graphics;

namespace MadLibsApp.Tests.Converters;

public class CategoryColorConverterEdgeTests
{
    private readonly CategoryColorConverter _converter = new();

    [Fact]
    public void Convert_NullInput_ReturnsDefaultColor()
    {
        // Act
        var result =
            _converter.Convert(null, typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert - default case returns Sports color (0xB2, 0x22, 0x34)
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }

    [Fact]
    public void Convert_UnknownString_ReturnsDefaultColor()
    {
        // Act
        var result =
            _converter.Convert("Mystery", typeof(Color), null,
                System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert - default case returns Sports color (0xB2, 0x22, 0x34)
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }

    [Fact]
    public void Convert_EmptyString_ReturnsDefaultColor()
    {
        // Act
        var result =
            _converter.Convert("", typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }

    [Fact]
    public void Convert_WhitespaceString_ReturnsDefaultColor()
    {
        // Act
        var result =
            _converter.Convert("    ", typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }

    [Fact]
    public void Convert_CaseSensitive_DoesNotMatch()
    {
        // Act - "animals" lowercase should not match "Animals"
        var result =
            _converter.Convert("animals", typeof(Color), null,
                System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert - returns default (Sports color) because switch is case-sensitive
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }

    [Fact]
    public void Convert_NonStringInput_ReturnsDefaultColor()
    {
        // Act - pass an integer, which won't cast to string category
        var result =
            _converter.Convert(42, typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture) as Color;

        // Assert - `value as string` returns null for int, so default case
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)0xB2 / 255.0f);
    }
}