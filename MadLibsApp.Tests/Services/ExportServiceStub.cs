using System.Threading.Tasks;
using MadLibsApp.Services;

namespace MadLibsApp.Tests.Services;

/// <summary>
/// Stub implementation of IExportService that captures calls without invoking MAUI APIs.
/// </summary>
public class ExportServiceStub : IExportService
{
    public string? LastTextTitle { get; private set; }
    public string? LastTextBody { get; private set; }
    public string? LastImageTitle { get; private set; }
    public string? LastImageBody { get; private set; }

    public int TextShareCallCount { get; private set; }
    public int ImageShareCallCount { get; private set; }

    public Task ShareAsTextAsync(string title, string storyText)
      {
        TextShareCallCount++;
        LastTextTitle = title;
        LastTextBody = storyText;
        return Task.CompletedTask;
      }

    public Task ShareAsImageAsync(string title, string storyText)
      {
        ImageShareCallCount++;
        LastImageTitle = title;
        LastImageBody = storyText;
        return Task.CompletedTask;
      }
}
