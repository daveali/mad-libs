namespace MadLibsApp.Tests;

using MadLibsApp.Models;

public class CompletedStoryModelTests
{
    [Fact]
    public void Constructor_DefaultValues_AreInitialized()
     {
        // Act
        var story = new CompletedStory();

        // Assert
        story.Id.Should().Be(0);
        story.StoryId.Should().Be(0);
        story.Title.Should().BeEmpty();
        story.FilledBlanks.Should().BeEmpty();
        story.FinalText.Should().BeEmpty();
        story.CreatedAt.Should().NotBe(default);
     }

    [Fact]
    public void Constructor_CreatedAt_IsNearUtcNow()
     {
        // Act
        var story = new CompletedStory();

        // Assert
        var diff = DateTime.UtcNow - story.CreatedAt;
        diff.TotalSeconds.Should().BeLessThan(5);
     }

    [Fact]
    public void StoryId_CanBeSet_ValueIsStored()
     {
        // Arrange
        var story = new CompletedStory();

        // Act
        story.StoryId = 42;

        // Assert
        story.StoryId.Should().Be(42);
     }

    [Fact]
    public void Title_CanBeSet_StringIsStored()
     {
        // Arrange
        var story = new CompletedStory();
        var title = "The Amazing Sloth";

        // Act
        story.Title = title;

        // Assert
        story.Title.Should().Be(title);
     }

    [Fact]
    public void FilledBlanks_CanBeSet_StringIsStored()
     {
        // Arrange
        var story = new CompletedStory();
        var blanksJson = "{0:\"lazy\",1:\"sloth\"}";

        // Act
        story.FilledBlanks = blanksJson;

        // Assert
        story.FilledBlanks.Should().Be(blanksJson);
     }

    [Fact]
    public void FinalText_CanBeSet_StringIsStored()
     {
        // Arrange
        var story = new CompletedStory();
        var text = "Once upon a time, there was a lazy sloth.";

        // Act
        story.FinalText = text;

        // Assert
        story.FinalText.Should().Be(text);
     }

    [Fact]
    public void CreatedAt_CanBeSet_ValueIsStored()
     {
        // Arrange
        var story = new CompletedStory();
        var date = new DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc);

        // Act
        story.CreatedAt = date;

        // Assert
        story.CreatedAt.Should().Be(date);
     }
}
