using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MadLibsApp.Models;
using MadLibsApp.Services;
using Microsoft.Extensions.Logging;

namespace MadLibsApp.ViewModels;

public partial class StoryListViewModel(IStoryService storyService, ILogger<StoryListViewModel> logger) : ViewModelBase
{
    private readonly ILogger<StoryListViewModel> _logger = logger;
    private List<Story> _allStories = new();

    [ObservableProperty] private ObservableCollection<Story> _stories = new();

    [ObservableProperty] private ObservableCollection<string> _categories = new();

    [ObservableProperty] private string _selectedCategory = string.Empty;

    [ObservableProperty] private bool _isLoading;

    [RelayCommand]
    private async Task LoadStoriesAsync()
    {
        _logger.LogInformation("LoadStories started");
        try
        {
            IsLoading = true;

            var categories = await storyService.GetCategoriesAsync();
            Categories = new ObservableCollection<string>(categories);

            var stories = await storyService.GetStoriesAsync();
            _allStories = stories;

            ApplyFilter();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LoadStories failed:");
        }
        finally
        {
            IsLoading = false;
        }

        _logger.LogInformation("LoadStories finished");
    }

    [RelayCommand]
    private void OnCategorySelected(string category)
    {
        SelectedCategory = category;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrEmpty(SelectedCategory)
            ? _allStories
            : _allStories.Where(s => s.Category == SelectedCategory).ToList();

        Stories = new ObservableCollection<Story>(filtered);
        foreach (var storey in Stories)
        {
            _logger.LogInformation($"Title: {storey.Title} - Category: {storey.Category}");
        }
    }
}