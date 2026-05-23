using MadLibsApp.Models;
using MadLibsApp.Services;
using MadLibsApp.Tests.Services;
using MadLibsApp.ViewModels;
using NSubstitute;

namespace MadLibsApp.Tests.ViewModels;

public class ResultViewModelTests
{
       [Fact]
    public void Constructor_DefaultValues_AreInitialized()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();

            // Act
        var vm = new ResultViewModel(storyService, exportService);

            // Assert
        vm.Title.Should().BeEmpty();
        vm.FinalText.Should().BeEmpty();
        vm.IsLoading.Should().BeFalse();
         }

       [Fact]
    public async Task InitAsync_ValidStory_PopulatesTitleAndFinalText()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();

        var story = new Story
           {
            Id = 1,
            Title = "The Amazing Sloth",
            Template = "Once there was a [BLANK_0] sloth named [BLANK_1]."
           };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        var filledBlanks = new Dictionary<int, string> { { 0, "lazy" }, { 1, "Speedy" } };

            // Act
        await vm.InitAsync(1, filledBlanks);

            // Assert
        vm.Title.Should().Be("The Amazing Sloth");
        vm.FinalText.Should().Contain("lazy");
        vm.FinalText.Should().Contain("Speedy");
        vm.IsLoading.Should().BeFalse();
         }

       [Fact]
    public async Task InitAsync_NullStory_DoesNotCrash()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();
        storyService.GetStoryAsync(999).Returns(Task.FromResult<Story?>(null));

        var vm = new ResultViewModel(storyService, exportService);
        var filledBlanks = new Dictionary<int, string>();

            // Act & Assert - should not throw
        await vm.InitAsync(999, filledBlanks);
        vm.IsLoading.Should().BeFalse();
         }

       [Fact]
    public async Task ShareTextCommand_CallsExportService()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();

        var story = new Story { Id = 1, Title = "Test", Template = "Template text." };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        var filledBlanks = new Dictionary<int, string>();
        await vm.InitAsync(1, filledBlanks);

            // Act
        await vm.ShareTextCommand.ExecuteAsync(null);

            // Assert
        exportService.TextShareCallCount.Should().Be(1);
         }

       [Fact]
    public async Task ShareImageCommand_CallsExportService()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();

        var story = new Story { Id = 1, Title = "Test", Template = "Template text." };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        var filledBlanks = new Dictionary<int, string>();
        await vm.InitAsync(1, filledBlanks);

            // Act
        await vm.ShareImageCommand.ExecuteAsync(null);

            // Assert
        exportService.ImageShareCallCount.Should().Be(1);
         }

       [Fact]
    public async Task BackCommand_DoesNotThrow()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();
        var vm = new ResultViewModel(storyService, exportService);

            // Act & Assert - should not throw (Back is a no-op)
        vm.BackCommand.Execute(null);
         }

       [Fact]
    public async Task ShareTextCommand_ExportThrows_DoesNotCrash()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = Substitute.For<IExportService>();
        exportService.ShareAsTextAsync(Arg.Any<string>(), Arg.Any<string>())
             .Returns(Task.FromException(new Exception("Share failed")));

        var story = new Story { Id = 1, Title = "Test", Template = "text" };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        await vm.InitAsync(1, new Dictionary<int, string>());

            // Act & Assert - should not throw due to try/catch in ShareTextAsync
        await vm.ShareTextCommand.ExecuteAsync(null);
         }

       [Fact]
    public async Task ShareImageCommand_ExportThrows_DoesNotCrash()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = Substitute.For<IExportService>();
        exportService.ShareAsImageAsync(Arg.Any<string>(), Arg.Any<string>())
             .Returns(Task.FromException(new Exception("Share failed")));

        var story = new Story { Id = 1, Title = "Test", Template = "text" };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        await vm.InitAsync(1, new Dictionary<int, string>());

            // Act & Assert - should not throw due to try/catch in ShareImageAsync
        await vm.ShareImageCommand.ExecuteAsync(null);
         }

       [Fact]
    public async Task InitAsync_BuildsFinalTextCorrectly()
         {
            // Arrange
        var storyService = Substitute.For<IStoryService>();
        var exportService = new ExportServiceStub();

        var story = new Story
           {
            Id = 1,
            Title = "Test",
            Template = "Hello [BLANK_0], welcome to [BLANK_1]!"
           };
        storyService.GetStoryAsync(1).Returns(Task.FromResult<Story?>(story));

        var vm = new ResultViewModel(storyService, exportService);
        var filledBlanks = new Dictionary<int, string> { { 0, "World" }, { 1, "MadLibs" } };

            // Act
        await vm.InitAsync(1, filledBlanks);

            // Assert
        vm.FinalText.Should().Be("Hello World, welcome to MadLibs!");
         }
}
