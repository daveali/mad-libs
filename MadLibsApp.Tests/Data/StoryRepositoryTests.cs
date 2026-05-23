using MadLibsApp.Data;
using MadLibsApp.Models;

namespace MadLibsApp.Tests.Data;

public class StoryRepositoryTests
{
	[Fact]
    public async Task GetStoriesAsync_EmptyDb_ReturnsEmptyList()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);

          // Act
        var stories = await repo.GetStoriesAsync();

          // Assert
        stories.Should().BeEmpty();
       }

	[Fact]
    public async Task InsertStoryAsync_ThenGetStories_ReturnsInsertedStory()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var story = new Story { Title = "Test Story", Category = "Adventure", Template = "Once there was a [BLANK_1]." };

          // Act
        var insertedId = await repo.InsertStoryAsync(story);
        var stories = await repo.GetStoriesAsync();

          // Assert
        insertedId.Should().BeGreaterThan(0);
        stories.Should().ContainSingle();
        stories[0].Title.Should().Be("Test Story");
        stories[0].Category.Should().Be("Adventure");
       }

	[Fact]
    public async Task GetStoryAsync_ExistingStory_ReturnsStory()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var story = new Story { Title = "Specific Story", Category = "Fantasy" };
        var id = await repo.InsertStoryAsync(story);

          // Act
        var result = await repo.GetStoryAsync(id);

          // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Specific Story");
       }

	[Fact]
    public async Task GetStoryAsync_NonExistingStory_ReturnsNull()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);

          // Act
        var result = await repo.GetStoryAsync(9999);

          // Assert
        result.Should().BeNull();
       }

	[Fact]
    public async Task GetStoriesByCategoryAsync_MatchingCategory_ReturnsFiltered()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Animals" });
        await repo.InsertStoryAsync(new Story { Title = "Adv1", Category = "Adventure" });
        await repo.InsertStoryAsync(new Story { Title = "A2", Category = "Animals" });

          // Act
        var result = await repo.GetStoriesByCategoryAsync("Animals");

          // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(s => s.Category == "Animals");
       }

	[Fact]
    public async Task GetStoriesByCategoryAsync_NoMatch_ReturnsEmpty()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Animals" });

          // Act
        var result = await repo.GetStoriesByCategoryAsync("Fantasy");

          // Assert
        result.Should().BeEmpty();
       }

	[Fact]
    public async Task InsertBlankAsync_ThenGetBlanks_ReturnsBlank()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var storyId = await repo.InsertStoryAsync(new Story { Title = "Test" });
        var blank = new StoryBlank { StoryId = storyId, Position = 0, Hint = "A noun", PartOfSpeech = "noun" };

          // Act
        var inserted = await repo.InsertBlankAsync(blank);
        var blanks = await repo.GetBlanksForStoryAsync(storyId);

          // Assert
        inserted.Should().BeGreaterThan(0);
        blanks.Should().ContainSingle();
        blanks[0].Hint.Should().Be("A noun");
       }

	[Fact]
    public async Task GetBlanksForStoryAsync_OrderedByPosition()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var storyId = await repo.InsertStoryAsync(new Story { Title = "Test" });

         // Insert blanks out of order
        await repo.InsertBlankAsync(new StoryBlank { StoryId = storyId, Position = 2, Hint = "Third", PartOfSpeech = "noun" });
        await repo.InsertBlankAsync(new StoryBlank { StoryId = storyId, Position = 0, Hint = "First", PartOfSpeech = "noun" });
        await repo.InsertBlankAsync(new StoryBlank { StoryId = storyId, Position = 1, Hint = "Second", PartOfSpeech = "noun" });

          // Act
        var blanks = await repo.GetBlanksForStoryAsync(storyId);

          // Assert
        blanks.Should().HaveCount(3);
        blanks[0].Hint.Should().Be("First");
        blanks[1].Hint.Should().Be("Second");
        blanks[2].Hint.Should().Be("Third");
       }

	[Fact]
    public async Task SaveCompletedStoryAsync_ThenGet_ReturnsCompletedStory()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var completed = new CompletedStory
          {
            StoryId = 1,
            Title = "The Amazing Sloth",
            FilledBlanks = "{0:\"lazy\",1:\"Speedy\"}",
            FinalText = "Once there was a lazy sloth named Speedy."
          };

          // Act
        var inserted = await repo.SaveCompletedStoryAsync(completed);
        var result = await repo.GetCompletedStoriesAsync();

          // Assert
        inserted.Should().BeGreaterThan(0);
        result.Should().ContainSingle();
        result[0].Title.Should().Be("The Amazing Sloth");
       }

	[Fact]
    public async Task GetCompletedStoriesAsync_OrderedNewestFirst()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);

        await repo.SaveCompletedStoryAsync(new CompletedStory { StoryId = 1, Title = "Old", CreatedAt = DateTime.UtcNow.AddHours(-2) });
        await repo.SaveCompletedStoryAsync(new CompletedStory { StoryId = 2, Title = "New", CreatedAt = DateTime.UtcNow });

          // Act
        var result = await repo.GetCompletedStoriesAsync();

          // Assert
        result.Should().HaveCount(2);
        result[0].Title.Should().Be("New");
        result[1].Title.Should().Be("Old");
       }

	[Fact]
    public async Task GetCompletedStoryAsync_ExistingId_ReturnsStory()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var id = await repo.SaveCompletedStoryAsync(new CompletedStory { StoryId = 1, Title = "Find Me" });

          // Act
        var result = await repo.GetCompletedStoryAsync(id);

          // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Find Me");
       }

	[Fact]
    public async Task GetCompletedStoryAsync_NonExistingId_ReturnsNull()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);

          // Act
        var result = await repo.GetCompletedStoryAsync(9999);

          // Assert
        result.Should().BeNull();
       }

	[Fact]
    public async Task DeleteCompletedStoryAsync_RemovesStory()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var id = await repo.SaveCompletedStoryAsync(new CompletedStory { StoryId = 1, Title = "Delete Me" });

          // Act
        var deleted = await repo.DeleteCompletedStoryAsync(id);
        var result = await repo.GetCompletedStoryAsync(id);

          // Assert
        deleted.Should().BeGreaterThan(0);
        result.Should().BeNull();
       }

	[Fact]
    public async Task HasStoriesAsync_NoStories_ReturnsFalse()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);

          // Act
        var hasStories = await repo.HasStoriesAsync();

          // Assert
        hasStories.Should().BeFalse();
       }

	[Fact]
    public async Task HasStoriesAsync_HasStories_ReturnsTrue()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        await repo.InsertStoryAsync(new Story { Title = "Test" });

          // Act
        var hasStories = await repo.HasStoriesAsync();

          // Assert
        hasStories.Should().BeTrue();
       }

	[Fact]
    public async Task GetStories_IncludesBlanks()
       {
          // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var repo = new StoryRepository(connection);
        var storyId = await repo.InsertStoryAsync(new Story { Title = "Test" });
        await repo.InsertBlankAsync(new StoryBlank { StoryId = storyId, Position = 0, Hint = "A noun", PartOfSpeech = "noun" });
        await repo.InsertBlankAsync(new StoryBlank { StoryId = storyId, Position = 1, Hint = "A verb", PartOfSpeech = "verb" });

          // Act
        var stories = await repo.GetStoriesAsync();

          // Assert
        stories.Should().ContainSingle();
        stories[0].Blanks.Should().HaveCount(2);
       }
}
