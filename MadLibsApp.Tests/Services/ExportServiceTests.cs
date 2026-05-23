using MadLibsApp.Services;

namespace MadLibsApp.Tests.Services;

/// <summary>
/// Tests for IExportService contract and stub. The real ExportService depends on MAUI types
/// (Share.Default, SkiaSharp) which are unavailable in net10.0 unit test context.
/// These tests verify the interface contract using a stub implementation.
/// </summary>
public class ExportServiceTests
{
     [Fact]
    public void Stub_IsValidExportService_ImplementsInterface()
      {
         // Act
        var stub = new ExportServiceStub();

         // Assert
        stub.Should().BeAssignableTo<IExportService>();
      }

     [Fact]
    public async Task ShareAsTextAsync_CapturesTitleAndBody()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsTextAsync("Test Title", "This is the story text.");

         // Assert
        service.LastTextTitle.Should().Be("Test Title");
        service.LastTextBody.Should().Be("This is the story text.");
      }

     [Fact]
    public async Task ShareAsTextAsync_IncrementsCallCount()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsTextAsync("Title", "Body");
        await service.ShareAsTextAsync("Title2", "Body2");

         // Assert
        service.TextShareCallCount.Should().Be(2);
      }

     [Fact]
    public async Task ShareAsImageAsync_CapturesTitleAndBody()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsImageAsync("Image Title", "Story content.");

         // Assert
        service.LastImageTitle.Should().Be("Image Title");
        service.LastImageBody.Should().Be("Story content.");
      }

     [Fact]
    public async Task ShareAsImageAsync_IncrementsCallCount()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsImageAsync("T1", "B1");
        await service.ShareAsImageAsync("T2", "B2");
        await service.ShareAsImageAsync("T3", "B3");

         // Assert
        service.ImageShareCallCount.Should().Be(3);
      }

     [Fact]
    public async Task ShareAsTextAsync_DoesNotAffectImageCount()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsTextAsync("Title", "Body");

         // Assert
        service.ImageShareCallCount.Should().Be(0);
      }

     [Fact]
    public async Task ShareAsImageAsync_DoesNotAffectTextCount()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act
        await service.ShareAsImageAsync("Title", "Body");

         // Assert
        service.TextShareCallCount.Should().Be(0);
      }

     [Fact]
    public async Task ShareAsTextAsync_WithEmptyStrings_AcceptsInput()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act & Assert - should not throw
        await service.ShareAsTextAsync("", "");
        service.TextShareCallCount.Should().Be(1);
      }

     [Fact]
    public async Task ShareAsImageAsync_WithEmptyStrings_AcceptsInput()
      {
         // Arrange
        var service = new ExportServiceStub();

         // Act & Assert - should not throw
        await service.ShareAsImageAsync("", "");
        service.ImageShareCallCount.Should().Be(1);
      }
}
