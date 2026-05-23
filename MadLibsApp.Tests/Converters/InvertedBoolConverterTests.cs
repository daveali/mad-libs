using MadLibsApp.Converters;

namespace MadLibsApp.Tests.Converters;

public class InvertedBoolConverterTests
{
    private readonly InvertedBoolConverter _converter = new();

       [Fact]
    public void Convert_True_ReturnsFalse()
        {
           // Act
        var result = _converter.Convert(true, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
        result.Should().Be(false);
        }

       [Fact]
    public void Convert_False_ReturnsTrue()
        {
           // Act
        var result = _converter.Convert(false, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
        result.Should().Be(true);
        }

       [Fact]
    public void Convert_Null_ReturnsFalse()
        {
           // Act
        var result = _converter.Convert(null, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert - `value is bool b` fails for null, returns false
        result.Should().Be(false);
        }

       [Fact]
    public void ConvertBack_True_ReturnsFalse()
        {
           // Act
        var result = _converter.ConvertBack(true, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
           result.Should().Be(false);
        }

       [Fact]
    public void ConvertBack_False_ReturnsTrue()
        {
           // Act
        var result = _converter.ConvertBack(false, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
        result.Should().Be(true);
        }

       [Fact]
    public void Convert_NonBool_ReturnsFalse()
        {
           // Act - pass a string, which won't match `is bool b`
        var result = _converter.Convert("not a bool", typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
        result.Should().Be(false);
        }

       [Fact]
    public void ConvertBack_NonBool_ReturnsFalse()
        {
           // Act
        var result = _converter.ConvertBack(42, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

           // Assert
        result.Should().Be(false);
        }
}
