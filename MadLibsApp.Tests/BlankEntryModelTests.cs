namespace MadLibsApp.Tests;

using MadLibsApp.ViewModels;

public class BlankEntryModelTests
{
    [Fact]
    public void Constructor_DefaultValues_AreInitialized()
     {
        // Act
        var entry = new BlankEntry();

        // Assert
        entry.BlankIndex.Should().Be(0);
        entry.Hint.Should().BeEmpty();
        entry.PartOfSpeech.Should().BeEmpty();
        entry.UserInput.Should().BeEmpty();
     }

    [Fact]
    public void BlankIndex_CanBeSet_ValueIsStored()
     {
        // Arrange
        var entry = new BlankEntry();

        // Act
        entry.BlankIndex = 5;

        // Assert
        entry.BlankIndex.Should().Be(5);
     }

    [Theory]
    [InlineData("noun")]
    [InlineData("verb")]
    [InlineData("adjective")]
    public void PartOfSpeech_CanBeSet_StringIsStored(string pos)
     {
        // Arrange
        var entry = new BlankEntry();

        // Act
        entry.PartOfSpeech = pos;

        // Assert
        entry.PartOfSpeech.Should().Be(pos);
     }

    [Theory]
    [InlineData("A name")]
    [InlineData("Verb ending in -ing")]
    [InlineData("Adjective describing a feeling")]
    public void Hint_CanBeSet_StringIsStored(string hint)
     {
        // Arrange
        var entry = new BlankEntry();

        // Act
        entry.Hint = hint;

        // Assert
        entry.Hint.Should().Be(hint);
     }

    [Theory]
    [InlineData("lazy")]
    [InlineData("run")]
    [InlineData("beautiful")]
    public void UserInput_CanBeSet_StringIsStored(string input)
     {
        // Arrange
        var entry = new BlankEntry();

        // Act
        entry.UserInput = input;

        // Assert
        entry.UserInput.Should().Be(input);
     }
}
