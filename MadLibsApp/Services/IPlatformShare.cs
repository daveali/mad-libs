using System.Threading.Tasks;

namespace MadLibsApp.Services;

public interface IPlatformShare
{
    Task ShareTextAsync(string title, string text);
    Task ShareFileAsync(string title, byte[] fileData, string fileName, string mimeType);
}
