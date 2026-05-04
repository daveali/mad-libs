namespace MadLibsApp.Views;

using System.Text.Json;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using Microsoft.Maui.Controls;

public partial class PlayStoryPage : ContentPage
{
    private readonly IStoryService _storyService;
    private PlayStoryViewModel? _viewModel;

    // StoryId is passed as query parameter in navigation: //PlayStoryPage?storyId=1
    public int StoryId { get; set; }

    public PlayStoryPage(IStoryService storyService)
    {
        InitializeComponent();
        _storyService = storyService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _viewModel = new PlayStoryViewModel(_storyService);
        BindingContext = _viewModel;

        await _viewModel.InitAsync(StoryId);

        WordEntry.Focus();
    }

    private async void OnEntryCompleted(object sender, EventArgs e)
    {
        if (_viewModel == null)
            return;

        if (_viewModel.IsSubmitButtonVisible)
        {
            await _viewModel.CompleteCommand.ExecuteAsync(null);

            var filledBlanks = _viewModel.CompletionData;
            if (filledBlanks != null)
            {
                var encodedJson = Uri.EscapeDataString(JsonSerializer.Serialize(filledBlanks));
                await Shell.Current.GoToAsync($"//ResultPage?storyId={StoryId}&filledBlanks={encodedJson}");
            }
        }
        else
        {
            await _viewModel.NextCommand.ExecuteAsync(null);
            WordEntry.Focus();
        }
    }
}