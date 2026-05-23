using System;
using FluentAssertions;
using MadLibsApp.Converters;
using Microsoft.Maui.Graphics;

namespace MadLibsApp.Tests.Converters;

public class CategoryColorConverterTests
{
    private readonly CategoryColorConverter _converter = new();

      [Theory]
       [InlineData("Animals", 0x5B, 0x8C, 0x5A)]
       [InlineData("Adventure", 0x4A, 0x90, 0xD9)]
       [InlineData("Fantasy", 0x7B, 0x68, 0xAE)]
       [InlineData("School", 0xE8, 0x85, 0x3D)]
       [InlineData("Food", 0xD4, 0x62, 0x6E)]
       [InlineData("Sports", 0xB2, 0x22, 0x34)]
    public void Convert_KnownCategory_ReturnsExpectedColor(string category, byte r, byte g, byte b)
      {
          // Act
        var result = _converter.Convert(category, typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture) as Color;

          // Assert
        result.Should().NotBeNull();
        result!.Red.Should().Be((float)r / 255.0f);
        result.Green.Should().Be((float)g / 255.0f);
        result.Blue.Should().Be((float)b / 255.0f);
      }

      [Fact]
    public void Convert_KnownCategory_ReturnsColorType()
      {
          // Act
        var result = _converter.Convert("Animals", typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture);

          // Assert
        result.Should().BeOfType<Color>();
      }

      [Fact]
    public void ConvertBack_ThrowsNotSupportedException()
      {
          // Arrange
        var converter = _converter;

          // Act & Assert
        Func<object?> action = () => converter.ConvertBack(Colors.Red, typeof(string), null, System.Globalization.CultureInfo.InvariantCulture);
        action.Should().Throw<NotSupportedException>();
      }
}
