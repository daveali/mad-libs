namespace MadLibsApp.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Services;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class ResultViewModel(IStoryService storyService, IExportService exportService) : ViewModelBase
{
    [ObservableProperty] private string _title = "";

    [ObservableProperty] private string _finalText = "";

    [ObservableProperty] private bool _isLoading;

    public async Task InitAsync(int storyId, Dictionary<int, string> filledBlanks)
    {
        try
        {
            IsLoading = true;

            var story = await storyService.GetStoryAsync(storyId);
            if (story == null)
                return;

            Title = story.Title;
            FinalText = BuildFinalText(story.Template, filledBlanks);
        }
        catch
        {
            // Silently fail
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ShareTextAsync()
    {
        try
        {
            await exportService.ShareAsTextAsync(Title, FinalText);
        }
        catch
        {
            // Silently fail
        }
    }

    [RelayCommand]
    private async Task ShareImageAsync()
    {
        try
        {
            await exportService.ShareAsImageAsync(Title, FinalText);
        }
        catch
        {
            // Silently fail
        }
    }

    [RelayCommand]
    private void Back()
    {
        // Caller handles navigation
    }

    private static string BuildFinalText(string template, Dictionary<int, string> filledBlanks)
    {
        var text = template;
        foreach (var kvp in filledBlanks)
        {
            var placeholder = $"[BLANK_{kvp.Key}]";
            text = text.Replace(placeholder, kvp.Value);
        }

        return text;
    }
}