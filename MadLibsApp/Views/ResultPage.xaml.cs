namespace MadLibsApp.Views;

using System.Text.Json;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using Microsoft.Maui.Controls;

public partial class ResultPage : ContentPage
{
    private readonly ResultViewModel _viewModel;

    public ResultPage(IStoryService storyService, IExportService exportService)
    {
        InitializeComponent();
        _viewModel = new ResultViewModel(storyService, exportService);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var storyId = 0;
        var filledBlanksJson = "";

        // Parse query parameters from shell navigation
        if (Shell.Current?.CurrentItem?.Route is string route)
        {
            var queryStart = route.IndexOf('?');
            if (queryStart >= 0)
            {
                var queryString = route.Substring(queryStart + 1);
                var parameters = queryString.Split('&')
                    .Select(p => p.Split('='))
                    .Where(p => p.Length == 2)
                    .ToDictionary(p => p[0], p => Uri.UnescapeDataString(p[1]));

                if (parameters.TryGetValue("storyId", out var storyIdStr) && int.TryParse(storyIdStr, out var id))
                {
                    storyId = id;
                }
                if (parameters.TryGetValue("filledBlanks", out filledBlanksJson))
                {
                    filledBlanksJson = Uri.UnescapeDataString(filledBlanksJson);
                }
            }
        }

        if (storyId > 0 && !string.IsNullOrEmpty(filledBlanksJson))
        {
            try
            {
                var filledBlanks = JsonSerializer.Deserialize<Dictionary<int, string>>(filledBlanksJson);
                if (filledBlanks != null)
                {
                    await _viewModel.InitAsync(storyId, filledBlanks);
                }
            }
            catch
            {
                // Silently fail if JSON parsing fails
            }
        }
    }

    private async void OnPlayAnotherClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//StoryListPage");
    }
}