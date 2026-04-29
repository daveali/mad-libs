namespace MadLibsApp.Services;

using System.Threading.Tasks;

public interface IExportService
{
    Task ShareAsTextAsync(string title, string storyText);
    Task ShareAsImageAsync(string title, string storyText);
}
