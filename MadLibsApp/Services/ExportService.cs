namespace MadLibsApp.Services;

using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using SkiaSharp;

public class ExportService : IExportService
{
    public async Task ShareAsTextAsync(string title, string storyText)
      {
        var text = $"{title}\n\n{storyText}\n\n— Created with Mad Libs App";
        await Share.Default.RequestAsync(new ShareTextRequest
          {
            Text = text,
            Title = title
          });
      }

    public async Task ShareAsImageAsync(string title, string storyText)
      {
        var imagePath = GenerateStoryImage(title, storyText);

        await Share.Default.RequestAsync(new ShareFileRequest
          {
            File = new ShareFile(imagePath),
            Title = title
          });
      }

    string GenerateStoryImage(string title, string storyText)
      {
          // Image dimensions
        const int width = 1080;
        const int padding = 80;
        const int titleFontSize = 48;
        const int bodyFontSize = 32;
        const int lineHeightExtra = 16;

          // Colors
        var backgroundColor = new SKColor(0xFDF6E3); // Warm cream
        var darkBrown = new SKColor(0x4A3728);        // Dark brown

          // Create bitmap with initial height; we will crop after measuring text
        using var initialBitmap = new SKBitmap(width, 4000);
        using var canvas = new SKCanvas(initialBitmap);
        canvas.Clear(backgroundColor);

          // Title font and paint
        using var titleFont = new SKFont(
            SKTypeface.FromFamilyName("serif", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            titleFontSize);
        using var titlePaint = new SKPaint { Color = darkBrown, IsAntialias = true };

          // Body font and paint
        using var bodyFont = new SKFont(
            SKTypeface.FromFamilyName("sans-serif", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            bodyFontSize);
        using var bodyPaint = new SKPaint { Color = darkBrown, IsAntialias = true };

          // Draw title (centered horizontally)
        var titleWidth = titleFont.MeasureText(title);
        var titleX = (width - titleWidth) / 2f;
        canvas.DrawText(title, titleX, padding + titleFontSize, SKTextAlign.Left, titleFont, titlePaint);

          // Draw story text with word wrap
        var y = padding + titleFontSize + 60;
        var maxWidth = width - (padding * 2);

        var lines = WrapText(storyText, bodyFont, maxWidth);
        foreach (var line in lines)
          {
            canvas.DrawText(line, padding, y, SKTextAlign.Left, bodyFont, bodyPaint);
            y += bodyFontSize + lineHeightExtra;

            if (y > initialBitmap.Height - padding * 2)
                break;
          }

          // Draw footer
        var footer = "— Mad Libs App";
        canvas.DrawText(footer, padding, y + 40, SKTextAlign.Left, bodyFont, bodyPaint);

          // Calculate the actual required height and crop
        var actualHeight = (int)(y + 40 + bodyFontSize);
        actualHeight = System.Math.Max(actualHeight, padding * 4);

        using var finalBitmap = new SKBitmap(width, actualHeight);
        using var finalCanvas = new SKCanvas(finalBitmap);
        finalCanvas.Clear(backgroundColor);
        finalCanvas.DrawBitmap(initialBitmap, 0, 0);

          // Save to file
        var fileName = $"madlibs_{System.DateTime.UtcNow:yyyyMMddHHmmss}.png";
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

        using var image = SKImage.FromBitmap(finalBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var fileStream = File.Create(filePath);
        data.SaveTo(fileStream);

        return filePath;
      }

    List<string> WrapText(string text, SKFont font, float maxWidth)
      {
        var lines = new List<string>();
        var words = text.Split(' ');
        var currentLine = string.Empty;

        foreach (var word in words)
          {
            var testLine = string.IsNullOrEmpty(currentLine) ? word : $"{currentLine} {word}";
            var lineWidth = font.MeasureText(testLine);

            if (lineWidth > maxWidth && !string.IsNullOrEmpty(currentLine))
              {
                lines.Add(currentLine);
                currentLine = word;
              }
            else
              {
                currentLine = testLine;
              }
          }

        if (!string.IsNullOrEmpty(currentLine))
            lines.Add(currentLine);

        return lines;
      }
}
