namespace MadLibsApp.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MadLibsApp.Models;
using MadLibsApp.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

public partial class PlayStoryViewModel : ViewModelBase
{
    private readonly IStoryService _storyService;
    private List<StoryBlank>? _blanks;

    public Dictionary<int, string>? CompletionData { get; private set; }

    [ObservableProperty]
    public partial Story CurrentStory { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<BlankEntry> Blanks { get; set; } = new();

    [ObservableProperty]
    public partial int CurrentBlankIndex { get; set; }

    [ObservableProperty]
    public partial string ProgressText { get; set; } = "";

    [ObservableProperty]
    public partial bool ShowPrevious { get; set; }

    public bool IsSubmitButtonVisible { get; set; }

    [ObservableProperty]
    partial double Progress { get; set; }

    public BlankEntry? CurrentBlank => Blanks.Count > CurrentBlankIndex ? Blanks[CurrentBlankIndex] : null;

    public PlayStoryViewModel(IStoryService storyService)
    {
        _storyService = storyService;
    }

    public async Task InitAsync(int storyId)
    {
        try
        {
            IsBusy = true;

            var story = await _storyService.GetStoryAsync(storyId);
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
        catch
        {
            // Silently fail
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    async Task NextAsync()
    {
        var current = Blanks[CurrentBlankIndex];
        if (string.IsNullOrWhiteSpace(current.UserInput))
            return;

        CurrentBlankIndex++;
        UpdateUiState();

        await Task.CompletedTask;
    }

    [RelayCommand]
    async Task PreviousAsync()
    {
        if (CurrentBlankIndex > 0)
        {
            CurrentBlankIndex--;
            UpdateUiState();
        }

        await Task.CompletedTask;
    }

    [RelayCommand]
    async Task CompleteAsync()
    {
        var current = Blanks[CurrentBlankIndex];
        if (string.IsNullOrWhiteSpace(current.UserInput))
            return;

        var filledBlanks = new Dictionary<int, string>();
        foreach (var entry in Blanks)
        {
            filledBlanks[entry.BlankIndex] = entry.UserInput;
        }

        CompletionData = filledBlanks;

        await _storyService.SaveCompletedStoryAsync(
            CurrentStory.Id,
            CurrentStory.Title,
            filledBlanks,
            BuildFinalText()
        );
    }

    partial void OnCurrentBlankIndexChanged(int value)
    {
        UpdateUiState();
    }

    void UpdateUiState()
    {
        if (_blanks == null || _blanks.Count == 0)
            return;

        var total = _blanks.Count;
        ProgressText = $"Question {CurrentBlankIndex + 1} of {total}";
        ShowPrevious = CurrentBlankIndex > 0;
        IsSubmitButtonVisible = CurrentBlankIndex == total - 1;
    }

    string BuildFinalText()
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

public partial class BlankEntry : ObservableObject
{
    public int BlankIndex { get; set; }

    public string Hint { get; set; } = "";

    public string PartOfSpeech { get; set; } = "";

    public string UserInput { get; set; } = "";
}
