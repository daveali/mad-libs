namespace MadLibsApp.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MadLibsApp.Models;
using MadLibsApp.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

public partial class StoryListViewModel : ViewModelBase
{
    private readonly IStoryService _storyService;
    private List<Story> _allStories = new();

    [ObservableProperty]
    private ObservableCollection<Story> _stories = new();

    [ObservableProperty]
    private ObservableCollection<string> _categories = new();

    [ObservableProperty]
    private string _selectedCategory = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public StoryListViewModel(IStoryService storyService)
    {
        _storyService = storyService;
    }

    [RelayCommand]
    async Task LoadStoriesAsync()
    {
        try
        {
            IsLoading = true;

            var categories = await _storyService.GetCategoriesAsync();
            Categories = new ObservableCollection<string>(categories);

            var stories = await _storyService.GetStoriesAsync();
            _allStories = stories;

            ApplyFilter();
        }
        catch
        {
            // Silently fail; UI stays in last known state
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
   private void OnCategorySelected(string category)
    {
        SelectedCategory = category;
        ApplyFilter();
    }

    void ApplyFilter()
    {
        var filtered = string.IsNullOrEmpty(SelectedCategory)
            ? _allStories
            : _allStories.Where(s => s.Category == SelectedCategory).ToList();

        Stories = new ObservableCollection<Story>(filtered);
    }
}