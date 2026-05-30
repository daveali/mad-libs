using MadLibsApp.Models;
using MadLibsApp.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls;

namespace MadLibsApp.Views;

public partial class StoryListPage : ContentPage
{
    private readonly StoryListViewModel _viewModel;
    private readonly ILogger<StoryListPage> _logger;

    public StoryListPage(StoryListViewModel viewModel, ILogger<StoryListPage> logger)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _logger = logger;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadStoriesCommand.Execute(null);
        _logger.LogInformation("StoryListPage OnAppearing");
    }

    private async void OnStorySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Story selectedStory)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Shell.Current.GoToAsync($"PlayStoryPage?storyId={selectedStory.Id}");
        }
    }
}