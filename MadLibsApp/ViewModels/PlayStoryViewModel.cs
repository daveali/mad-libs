using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MadLibsApp.Models;
using MadLibsApp.Services;

namespace MadLibsApp.ViewModels;

public partial class PlayStoryViewModel(IStoryService storyService) : ViewModelBase
{
    private List<StoryBlank>? _blanks;

    public Dictionary<int, string>? CompletionData { get; private set; }

    [ObservableProperty] public partial Story CurrentStory { get; set; } = new();

    [ObservableProperty] public partial ObservableCollection<BlankEntry> Blanks { get; set; } = new();

    [ObservableProperty] public partial int CurrentBlankIndex { get; set; }

    [ObservableProperty] public partial string ProgressText { get; set; } = "";

    [ObservableProperty] public partial bool ShowPrevious { get; set; }

    [ObservableProperty] public partial bool IsSubmitButtonVisible { get; set; }

    [ObservableProperty] private partial double Progress { get; set; }

    public BlankEntry? CurrentBlank => Blanks.Count > CurrentBlankIndex ? Blanks[CurrentBlankIndex] : null;

    public async Task InitAsync(int storyId)
    {
        try
        {
            IsBusy = true;

            // Ensure the StoryService has finished all background initialization (seeding/caching)
            await storyService.InitializeAsync();

            var story = await storyService.GetStoryAsync(storyId);
            if (story == null)
                return;

            CurrentStory = story;
            _blanks = story.Blanks;

            Blanks = new ObservableCollection<BlankEntry>(
                _blanks.Select((b, i) => new BlankEntry
                {
                    BlankIndex = i,
                    Hint = b.Hint,
                    PartOfSpeech = b.PartOfSpeech,
                    UserInput = ""
                })
            );

            CurrentBlankIndex = 0;
            UpdateUiState();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"InitAsync failed: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task NextAsync()
    {
        var current = Blanks[CurrentBlankIndex];
        if (string.IsNullOrWhiteSpace(current.UserInput))
            return;

        CurrentBlankIndex++;
        UpdateUiState();

        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task PreviousAsync()
    {
        if (CurrentBlankIndex > 0)
        {
            CurrentBlankIndex--;
            UpdateUiState();
        }

        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task CompleteAsync()
    {
        var current = Blanks[CurrentBlankIndex];
        if (string.IsNullOrWhiteSpace(current.UserInput))
            return;

        var filledBlanks = new Dictionary<int, string>();
        foreach (var entry in Blanks) filledBlanks[entry.BlankIndex] = entry.UserInput;

        CompletionData = filledBlanks;

        await storyService.SaveCompletedStoryAsync(
            CurrentStory.Id,
            CurrentStory.Title,
            filledBlanks,
            BuildFinalText()
        );
    }

    partial void OnBlanksChanged(ObservableCollection<BlankEntry> value)
    {
        OnPropertyChanged(nameof(CurrentBlank));
    }

    partial void OnCurrentBlankIndexChanged(int value)
    {
        UpdateUiState();
        OnPropertyChanged(nameof(CurrentBlank));
    }

    private void UpdateUiState()
    {
        if (_blanks == null || _blanks.Count == 0)
            return;

        var total = _blanks.Count;
        ProgressText = $"Question {CurrentBlankIndex + 1} of {total}";
        ShowPrevious = CurrentBlankIndex > 0;
        IsSubmitButtonVisible = CurrentBlankIndex == total - 1;
    }

    private string BuildFinalText()
    {
        var text = CurrentStory.Template;
        foreach (var entry in Blanks)
        {
            var placeholder = $"__{entry.BlankIndex + 1}__";
            text = text.Replace(placeholder, entry.UserInput);
        }

        return text;
    }
}

public class BlankEntry : ObservableObject
{
    private int _blankIndex;

    public int BlankIndex
    {
        get => _blankIndex;
        set => SetProperty(ref _blankIndex, value);
    }

    private string _hint = "";

    public string Hint
    {
        get => _hint;
        set => SetProperty(ref _hint, value);
    }

    private string _partOfSpeech = "";

    public string PartOfSpeech
    {
        get => _partOfSpeech;
        set => SetProperty(ref _partOfSpeech, value);
    }

    private string _userInput = "";

    public string UserInput
    {
        get => _userInput;
        set => SetProperty(ref _userInput, value);
    }
}