namespace MadLibsApp.Tests;

using MadLibsApp.Models;

public class StoryModelTests
{
    [Fact]
    public void Constructor_DefaultValues_AreInitialized()
     {
        // Act
        var story = new Story();

        // Assert
        story.Id.Should().Be(0);
        story.Title.Should().BeEmpty();
        story.Category.Should().BeEmpty();
        story.Template.Should().BeEmpty();
        story.Blanks.Should().BeEmpty();
     }

    [Fact]
    public void Constructor_Blanks_IsNotEmptyCollection()
     {
        // Act
        var story = new Story();

        // Assert
        story.Blanks.Should().NotBeNull();
        story.Blanks.Should().BeOfType<List<StoryBlank>>();
     }

    [Theory]
    [InlineData("The Amazing Sloth")]
    [InlineData("Penguin's Big Day")]
    [InlineData("Dragon School")]
    public void Title_CanBeSet_StringIsStored(string title)
     {
        // Arrange
        var story = new Story();

        // Act
        story.Title = title;

        // Assert
        story.Title.Should().Be(title);
     }

    [Theory]
    [InlineData("Animals")]
    [InlineData("Adventure")]
    [InlineData("Fantasy")]
    [InlineData("School")]
    [InlineData("Food")]
    [InlineData("Sports")]
    public void Category_CanBeSet_StringIsStored(string category)
     {
        // Arrange
        var story = new Story();

        // Act
        story.Category = category;

        // Assert
        story.Category.Should().Be(category);
     }

    [Fact]
    public void Template_CanBeSet_StringIsStored()
     {
        // Arrange
        var story = new Story();
        var template = "Once upon a time, there was a [BLANK_1] dragon.";

        // Act
        story.Template = template;

        // Assert
        story.Template.Should().Be(template);
     }

    [Fact]
    public void Id_CanBeSet_ValueIsStored()
     {
        // Arrange
        var story = new Story();

        // Act
        story.Id = 42;

        // Assert
        story.Id.Should().Be(42);
     }

    [Fact]
    public void Blanks_CanAddItems_ItemsAreStored()
     {
        // Arrange
        var story = new Story();
        var blank = new StoryBlank { Hint = "noun", PartOfSpeech = "noun", Position = 0 };

        // Act
        story.Blanks.Add(blank);

        // Assert
        story.Blanks.Should().ContainSingle();
        story.Blanks[0].Should().BeSameAs(blank);
     }
}
