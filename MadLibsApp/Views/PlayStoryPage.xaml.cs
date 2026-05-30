using System.Text.Json;
using MadLibsApp.ViewModels;
using Microsoft.Maui.Controls;

namespace MadLibsApp.Views;

// Implement IQueryAttributable to receive navigation parameters correctly
public partial class PlayStoryPage : ContentPage, IQueryAttributable
{
    private readonly PlayStoryViewModel _viewModel;

    // StoryId is now set by the IQueryAttributable implementation
    public int StoryId { get; private set; }

    public PlayStoryPage(PlayStoryViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Implement IQueryAttributable to receive query parameters
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("storyId", out var storyIdParam) && storyIdParam is string idString &&
            int.TryParse(idString, out var id))
        {
            StoryId = id;
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Story ID not found or invalid in navigation parameters.");
            StoryId = 0; // Set to 0 to trigger error handling in ViewModel
        }

        // Trigger the ViewModel initialization immediately upon receiving parameters
        // Since we are in the View, we call InitAsync directly
        Task.Run(async () => await _viewModel.InitAsync(StoryId));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Note: Initialization is now handled in ApplyQueryAttributes,
        // but we keep this for focus control if needed.
        WordEntry.Focus();
    }

    private async void OnEntryCompleted(object sender, EventArgs e)
    {
        if (_viewModel.IsSubmitButtonVisible)
        {
            await _viewModel.CompleteCommand.ExecuteAsync(null);

            var filledBlanks = _viewModel.CompletionData;
            if (filledBlanks != null)
            {
                var encodedJson = Uri.EscapeDataString(JsonSerializer.Serialize(filledBlanks));
                await Shell.Current.GoToAsync($"ResultPage?storyId={StoryId}&filledBlanks={encodedJson}");
            }
        }
        else
        {
            await _viewModel.NextCommand.ExecuteAsync(null);
            WordEntry.Focus();
        }
    }
}