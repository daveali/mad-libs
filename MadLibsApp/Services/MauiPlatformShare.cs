using System.IO;
using System.Threading.Tasks;

namespace MadLibsApp.Services;

public class MauiPlatformShare : IPlatformShare
{
    public async Task ShareTextAsync(string title, string text)
    {
        await Share.Default.RequestAsync(
            new ShareTextRequest
            {
                Text = text,
                Title = title
            });
    }

    public async Task ShareFileAsync(string title, byte[] fileData, string fileName, string mimeType)
    {
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
        await File.WriteAllBytesAsync(filePath, fileData);

        await Share.Default.RequestAsync(
            new ShareFileRequest
            {
                File = new ShareFile(filePath),
                Title = title
            });
    }
}
