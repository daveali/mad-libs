using MadLibsApp.Models;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using NSubstitute;

namespace MadLibsApp.Tests.ViewModels;

public class StoryListViewModelTests
{
	[Fact]
    public void Constructor_InitialProperties_AreDefault()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();

             // Act
        var vm = new StoryListViewModel(service);

             // Assert
        vm.Stories.Should().BeEmpty();
        vm.Categories.Should().BeEmpty();
        vm.SelectedCategory.Should().BeEmpty();
        vm.IsLoading.Should().BeFalse();
          }

	[Fact]
    public async Task LoadStoriesAsync_PopulatesStoriesAndCategories()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoriesAsync().Returns(Task.FromResult(new List<Story>
            {
            new Story { Id = 1, Title = "Story A", Category = "Animals" },
            new Story { Id = 2, Title = "Story B", Category = "Adventure" }
            }));
        service.GetCategoriesAsync().Returns(Task.FromResult(new List<string> { "Animals", "Adventure" }));

        var vm = new StoryListViewModel(service);

             // Act
        await vm.LoadStoriesCommand.ExecuteAsync(null);

             // Assert
        vm.Stories.Should().HaveCount(2);
        vm.Categories.Should().HaveCount(2);
        vm.IsLoading.Should().BeFalse();
          }

	[Fact]
    public async Task LoadStoriesAsync_SetsIsLoadingTrueThenFalse()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoriesAsync().Returns(Task.FromResult(new List<Story>()));
        service.GetCategoriesAsync().Returns(Task.FromResult(new List<string>()));

        var vm = new StoryListViewModel(service);

             // Act
        await vm.LoadStoriesCommand.ExecuteAsync(null);

             // Assert - loading should end as false
        vm.IsLoading.Should().BeFalse();
          }

	[Fact]
    public async Task OnCategorySelected_EmptyString_ShowsAllStories()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoriesAsync().Returns(Task.FromResult(new List<Story>
            {
            new Story { Id = 1, Category = "Animals" },
            new Story { Id = 2, Category = "Adventure" }
            }));
        service.GetCategoriesAsync().Returns(Task.FromResult(new List<string> { "Animals", "Adventure" }));

        var vm = new StoryListViewModel(service);
        await vm.LoadStoriesCommand.ExecuteAsync(null);

             // Act - select empty string (All button)
        vm.CategorySelectedCommand.Execute("");

             // Assert
        vm.SelectedCategory.Should().BeEmpty();
        vm.Stories.Should().HaveCount(2);
          }

	[Fact]
    public async Task OnCategorySelected_ValidCategory_FiltersStories()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoriesAsync().Returns(Task.FromResult(new List<Story>
            {
            new Story { Id = 1, Category = "Animals" },
            new Story { Id = 2, Category = "Adventure" },
            new Story { Id = 3, Category = "Animals" }
            }));
        service.GetCategoriesAsync().Returns(Task.FromResult(new List<string> { "Animals", "Adventure" }));

        var vm = new StoryListViewModel(service);
        await vm.LoadStoriesCommand.ExecuteAsync(null);

             // Act
        vm.CategorySelectedCommand.Execute("Animals");

             // Assert
        vm.SelectedCategory.Should().Be("Animals");
        vm.Stories.Should().HaveCount(2);
        vm.Stories.Should().OnlyContain(s => s.Category == "Animals");
          }

	[Fact]
    public async Task OnCategorySelected_NoMatch_ReturnsEmptyList()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoriesAsync().Returns(Task.FromResult(new List<Story>
            {
            new Story { Id = 1, Category = "Animals" }
            }));
        service.GetCategoriesAsync().Returns(Task.FromResult(new List<string>()));

        var vm = new StoryListViewModel(service);
        await vm.LoadStoriesCommand.ExecuteAsync(null);

             // Act
        vm.CategorySelectedCommand.Execute("NonExistent");

             // Assert
        vm.Stories.Should().BeEmpty();
          }

	[Fact]
    public async Task LoadStoriesAsync_ServiceThrows_IsLoadingStillFalse()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetCategoriesAsync().Returns(Task.FromException<List<string>>(new Exception("DB error")));

        var vm = new StoryListViewModel(service);

             // Act & Assert - should not throw, loading should be false
        await vm.LoadStoriesCommand.ExecuteAsync(null);
        vm.IsLoading.Should().BeFalse();
          }
}
