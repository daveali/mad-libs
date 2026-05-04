namespace MadLibsApp.Views;

using MadLibsApp.Models;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using Microsoft.Maui.Controls;

public partial class StoryListPage : ContentPage
{
    private readonly IStoryService _storyService;

    public StoryListPage(IStoryService storyService)
    {
        InitializeComponent();
        _storyService = storyService;
        BindingContext = new StoryListViewModel(storyService);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is StoryListViewModel viewModel)
        {
            viewModel.LoadStoriesCommand.Execute(null);
        }
    }

    private async void OnStorySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Story selectedStory)
        {
            ((CollectionView)sender).SelectedItem = null;

            await Shell.Current.GoToAsync($"//PlayStoryPage?storyId={selectedStory.Id}");
        }
    }

    private void OnCategoryClicked(object sender, EventArgs e)
    {
        // Category filtering now handled by OnCategorySelectedCommand with CommandParameter
        // This method is kept for backward compatibility but not used
    }
}