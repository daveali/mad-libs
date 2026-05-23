namespace MadLibsApp.Tests;

using MadLibsApp.Models;

public class StoryBlankModelTests
{
    [Fact]
    public void Constructor_DefaultValues_AreInitialized()
     {
        // Act
        var blank = new StoryBlank();

        // Assert
        blank.Id.Should().Be(0);
        blank.StoryId.Should().Be(0);
        blank.Position.Should().Be(0);
        blank.Hint.Should().BeEmpty();
        blank.PartOfSpeech.Should().BeEmpty();
     }

    [Fact]
    public void Id_CanBeSet_ValueIsStored()
     {
        // Arrange
        var blank = new StoryBlank();

        // Act
        blank.Id = 7;

        // Assert
        blank.Id.Should().Be(7);
     }

    [Fact]
    public void StoryId_CanBeSet_ValueIsStored()
     {
        // Arrange
        var blank = new StoryBlank();

        // Act
        blank.StoryId = 3;

        // Assert
        blank.StoryId.Should().Be(3);
     }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(99)]
    public void Position_CanBeSet_ValueIsStored(int position)
     {
        // Arrange
        var blank = new StoryBlank();

        // Act
        blank.Position = position;

        // Assert
        blank.Position.Should().Be(position);
     }

    [Theory]
    [InlineData("noun")]
    [InlineData("verb")]
    [InlineData("adjective")]
    [InlineData("adverb")]
    public void PartOfSpeech_CanBeSet_StringIsStored(string pos)
     {
        // Arrange
        var blank = new StoryBlank();

        // Act
        blank.PartOfSpeech = pos;

        // Assert
        blank.PartOfSpeech.Should().Be(pos);
     }

    [Theory]
    [InlineData("A name for your pet")]
    [InlineData("Verb ending in -ing")]
    [InlineData("Adjective describing a feeling")]
    public void Hint_CanBeSet_StringIsStored(string hint)
     {
        // Arrange
        var blank = new StoryBlank();

        // Act
        blank.Hint = hint;

        // Assert
        blank.Hint.Should().Be(hint);
     }
}
