namespace MadLibsApp.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MadLibsApp.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class ResultViewModel : ViewModelBase
{
    private readonly IStoryService _storyService;
    private readonly IExportService _exportService;

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private string _finalText = "";

    [ObservableProperty]
    private bool _isLoading;

    public ResultViewModel(IStoryService storyService, IExportService exportService)
    {
        _storyService = storyService;
        _exportService = exportService;
    }

    public async Task InitAsync(int storyId, Dictionary<int, string> filledBlanks)
    {
        try
        {
            IsLoading = true;

            var story = await _storyService.GetStoryAsync(storyId);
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
    async Task ShareTextAsync()
    {
        try
        {
            await _exportService.ShareAsTextAsync(Title, FinalText);
        }
        catch
        {
            // Silently fail
        }
    }

    [RelayCommand]
    async Task ShareImageAsync()
    {
        try
        {
            await _exportService.ShareAsImageAsync(Title, FinalText);
        }
        catch
        {
            // Silently fail
        }
    }

    [RelayCommand]
    void Back()
    {
        // Caller handles navigation
    }

    static string BuildFinalText(string template, Dictionary<int, string> filledBlanks)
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