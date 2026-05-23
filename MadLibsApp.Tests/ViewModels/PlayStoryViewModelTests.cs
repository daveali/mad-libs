using MadLibsApp.Models;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using NSubstitute;

namespace MadLibsApp.Tests.ViewModels;

public class PlayStoryViewModelTests
{
	[Fact]
    public void Constructor_DefaultValues_AreInitialized()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();

             // Act
        var vm = new PlayStoryViewModel(service);

             // Assert
        vm.CurrentStory.Should().NotBeNull();
        vm.Blanks.Should().BeEmpty();
        vm.CurrentBlankIndex.Should().Be(0);
        vm.IsSubmitButtonVisible.Should().BeFalse();
        vm.ShowPrevious.Should().BeFalse();
          }

	[Fact]
    public async Task InitAsync_ValidStory_LoadsBlanks()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Title = "Test",
            Template = "Once there was a __1__ animal.",
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "adjective", PartOfSpeech = "adjective" },
                new StoryBlank { Position = 1, Hint = "noun", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);

             // Act
        await vm.InitAsync(1);

             // Assert
        vm.CurrentStory.Should().BeSameAs(story);
        vm.Blanks.Should().HaveCount(2);
        vm.Blanks[0].PartOfSpeech.Should().Be("adjective");
        vm.Blanks[1].PartOfSpeech.Should().Be("noun");
          }

	[Fact]
    public async Task InitAsync_ValidStory_SetsUiState()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);

             // Act
        await vm.InitAsync(1);

             // Assert - first and only blank, so Submit button visible
        vm.IsSubmitButtonVisible.Should().BeTrue();
        vm.ShowPrevious.Should().BeFalse();
        vm.CurrentBlankIndex.Should().Be(0);
          }

	[Fact]
    public async Task InitAsync_NullStory_DoesNotCrash()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        service.GetStoryAsync(999).Returns(Task.FromResult<Story?>(null));

        var vm = new PlayStoryViewModel(service);

             // Act & Assert - should not throw
        await vm.InitAsync(999);
        vm.IsBusy.Should().BeFalse();
          }

	[Fact]
    public async Task NextCommand_WithEmptyInput_DoesNotAdvance()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" },
                new StoryBlank { Position = 1, Hint = "h", PartOfSpeech = "verb" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);

             // Don't fill UserInput - leave empty

             // Act
        await vm.NextCommand.ExecuteAsync(null);

             // Assert
        vm.CurrentBlankIndex.Should().Be(0);
          }

	[Fact]
    public async Task NextCommand_WithValidInput_Advances()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" },
                new StoryBlank { Position = 1, Hint = "h", PartOfSpeech = "verb" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);
        vm.Blanks[0].UserInput = "dog";

             // Act
        await vm.NextCommand.ExecuteAsync(null);

             // Assert
        vm.CurrentBlankIndex.Should().Be(1);
          }

	[Fact]
    public async Task PreviousCommand_DecrementsIndex()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" },
                new StoryBlank { Position = 1, Hint = "h", PartOfSpeech = "verb" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);
        vm.CurrentBlankIndex = 1;

             // Act
        await vm.PreviousCommand.ExecuteAsync(null);

             // Assert
        vm.CurrentBlankIndex.Should().Be(0);
          }

	[Fact]
    public async Task PreviousCommand_AtZero_DoesNotDecrement()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);

             // Act
        await vm.PreviousCommand.ExecuteAsync(null);

             // Assert - stays at 0, not negative
        vm.CurrentBlankIndex.Should().Be(0);
          }

	[Fact]
    public async Task CurrentBlank_ReturnsCorrectEntry()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "noun hint", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);

             // Act
        var current = vm.CurrentBlank;

             // Assert
        current.Should().NotBeNull();
        current!.PartOfSpeech.Should().Be("noun");
          }

	[Fact]
    public async Task CompleteCommand_PopulatesCompletionData()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Title = "Test Story",
            Template = "__1__ text.",
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);
        vm.Blanks[0].UserInput = "test";

             // Act
        await vm.CompleteCommand.ExecuteAsync(null);

             // Assert
        vm.CompletionData.Should().NotBeNull();
        vm.CompletionData!.Should().ContainKey(0);
        vm.CompletionData![0].Should().Be("test");
          }

	[Fact]
    public async Task CompleteCommand_WithEmptyInput_DoesNotComplete()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "h", PartOfSpeech = "noun" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);
         // Leave UserInput empty

             // Act
        await vm.CompleteCommand.ExecuteAsync(null);

             // Assert - CompletionData should remain null
        vm.CompletionData.Should().BeNull();
          }

	[Fact]
    public async Task InitAsync_MultiBlank_LastBlankShowsSubmit()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "a", PartOfSpeech = "noun" },
                new StoryBlank { Position = 1, Hint = "b", PartOfSpeech = "verb" },
                new StoryBlank { Position = 2, Hint = "c", PartOfSpeech = "adj" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);

             // Navigate to last blank
        vm.Blanks[0].UserInput = "x";
        await vm.NextCommand.ExecuteAsync(null);
        vm.Blanks[1].UserInput = "y";
        await vm.NextCommand.ExecuteAsync(null);

             // Assert - index 2 (last of 3), Submit should be visible
        vm.CurrentBlankIndex.Should().Be(2);
        vm.IsSubmitButtonVisible.Should().BeTrue();
          }

	[Fact]
    public async Task ProgressText_ShowsCorrectProgress()
          {
             // Arrange
        var service = Substitute.For<IStoryService>();
        var story = new Story
            {
            Id = 1,
            Blanks = new List<StoryBlank>
                {
                new StoryBlank { Position = 0, Hint = "a", PartOfSpeech = "noun" },
                new StoryBlank { Position = 1, Hint = "b", PartOfSpeech = "verb" }
                }
            };
        service.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new PlayStoryViewModel(service);
        await vm.InitAsync(1);

             // Assert
        vm.ProgressText.Should().Be("Question 1 of 2");
          }
}
