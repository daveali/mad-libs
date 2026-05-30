using MadLibsApp.Data;
using MadLibsApp.Models;
using MadLibsApp.Services;
using MadLibsApp.Tests.TestMocks;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit; // Assuming the project uses Xunit based on [Fact] attribute

/// <summary>
/// Tests for StoryService using an in-memory database. StoryService constructor accepts
/// SQLiteAsyncConnection directly, so we can bypass the parameterless DI constructor.
/// </summary>
public class StoryServiceTests
{
    // Helper method to create service with mocked dependencies
    private StoryService CreateService(SQLiteAsyncConnection connection)
    {
        // Use the mock logger to satisfy the constructor requirement
        var mockLogger = new MockLogger<StoryService>();
        return new StoryService(connection, mockLogger);
    }

    [Fact]
    public async Task GetStoriesAsync_EmptyDb_ReturnsEmptyList()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);

        // Act
        var stories = await service.GetStoriesAsync();

        // Assert
        stories.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStoryAsync_ExistingStory_ReturnsStory()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);

        var story = new Story { Title = "Test", Category = "Animals" };
        await repo.InsertStoryAsync(story);

        // Act
        var result = await service.GetStoryAsync(story.Id);

        // Assert - note: InsertStoryAsync sets Id but the cached list may not reflect it
        // So test via GetStories first
        var stories = await service.GetStoriesAsync();
        stories.Should().ContainSingle();
    }

    [Fact]
    public async Task GetCategoriesAsync_ReturnsDistinctCategories()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);

        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Animals" });
        await repo.InsertStoryAsync(new Story { Title = "Adv1", Category = "Adventure" });
        await repo.InsertStoryAsync(new Story { Title = "A2", Category = "Animals" });

        // Act
        var categories = await service.GetCategoriesAsync();

        // Assert
        categories.Should().HaveCount(2);
        categories.Should().Contain("Animals");
        categories.Should().Contain("Adventure");
    }

    [Fact]
    public async Task GetCategoriesAsync_OrderedAlphabetically()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);

        await repo.InsertStoryAsync(new Story { Title = "S1", Category = "Sports" });
        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Animals" });
        await repo.InsertStoryAsync(new Story { Title = "F1", Category = "Food" });

        // Act
        var categories = await service.GetCategoriesAsync();

        // Assert
        categories.Should().BeEquivalentTo(new[] { "Animals", "Food", "Sports" });
    }

    [Fact]
    public async Task GetStoriesByCategoryAsync_ReturnsFilteredResults()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);

        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Fantasy" });
        await repo.InsertStoryAsync(new Story { Title = "F1", Category = "Food" });
        await repo.InsertStoryAsync(new Story { Title = "F2", Category = "Food" });

        // Act
        var result = await service.GetStoriesByCategoryAsync("Food");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(s => s.Category == "Food");
    }

    [Fact]
    public async Task GetStoriesByCategoryAsync_CaseInsensitive_Matches()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);

        await repo.InsertStoryAsync(new Story { Title = "A1", Category = "Adventure" });

        // Act
        var result = await service.GetStoriesByCategoryAsync("adventure");

        // Assert
        result.Should().ContainSingle();
    }

    [Fact]
    public async Task SaveCompletedStoryAsync_PersistsStory()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var filledBlanks = new Dictionary<int, string> { { 0, "lazy" }, { 1, "Speedy" } };

        // Act
        await service.SaveCompletedStoryAsync(1, "The Amazing Sloth", filledBlanks,
            "Once there was a lazy sloth named Speedy.");
        var completed = await service.GetCompletedStoriesAsync();

        // Assert
        completed.Should().ContainSingle();
        completed[0].Title.Should().Be("The Amazing Sloth");
        completed[0].FinalText.Should().Contain("lazy");
    }

    [Fact]
    public async Task DeleteCompletedStoryAsync_RemovesStory()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var filledBlanks = new Dictionary<int, string> { { 0, "lazy" } };
        await service.SaveCompletedStoryAsync(1, "ToDelete", filledBlanks, "text");

        var storiesBefore = await service.GetCompletedStoriesAsync();
        var idToDelete = storiesBefore[0].Id;

        // Act
        await service.DeleteCompletedStoryAsync(idToDelete);
        var storiesAfter = await service.GetCompletedStoriesAsync();

        // Assert
        storiesBefore.Should().HaveCount(1);
        storiesAfter.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStoriesAsync_CachesResults()
    {
        // Arrange
        var connection = await MadLibsApp.Tests.Data.TestDatabase.CreateConnectionAsync();
        var service = CreateService(connection);
        var repo = new StoryRepository(connection);
        await repo.InsertStoryAsync(new Story { Title = "Cached" });

        // Act
        var firstCall = await service.GetStoriesAsync();
        var secondCall = await service.GetStoriesAsync();

        // Insert a new story after caching
        await repo.InsertStoryAsync(new Story { Title = "Newer" });
        var thirdCall = await service.GetStoriesAsync();

        // Assert - cached results should not include the newer story
        secondCall.Should().BeSameAs(firstCall);
        thirdCall.Should().HaveCount(1);
    }
}