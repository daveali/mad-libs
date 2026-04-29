namespace MadLibsApp.Services;

using MadLibsApp.Data;
using MadLibsApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public class StoryService : IStoryService
{
    private readonly StoryRepository _repository;
    private List<Story>? _cachedStories;

    // Primary constructor for DI with proper async initialization
    public StoryService(SQLiteAsyncConnection database)
    {
        _repository = new StoryRepository(database);
    }

    // Parameterless constructor for backward compatibility during initialization
    public StoryService() : this(DatabaseService.Instance.GetConnectionAsync().GetAwaiter().GetResult()) { }

    public async Task InitializeAsync()
    {
        await DatabaseService.Instance.InitializeAsync();

        if (!await _repository.HasStoriesAsync())
        {
            await SeedStoriesAsync();
        }
    }

    public async Task<List<Story>> GetStoriesAsync()
    {
        if (_cachedStories is not null)
            return _cachedStories;

        _cachedStories = await _repository.GetStoriesAsync();
        return _cachedStories;
    }

    public async Task<Story?> GetStoryAsync(int id)
    {
        var stories = await GetStoriesAsync();
        return stories.FirstOrDefault(s => s.Id == id);
    }

    public async Task<List<Story>> GetStoriesByCategoryAsync(string category)
    {
        var stories = await GetStoriesAsync();
        return stories.Where(s => s.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        var stories = await GetStoriesAsync();
        return stories.Select(s => s.Category).Distinct().OrderBy(c => c).ToList();
    }

    public async Task SaveCompletedStoryAsync(int storyId, string title, Dictionary<int, string> filledBlanks, string finalText)
    {
        var completed = new CompletedStory
        {
            StoryId = storyId,
            Title = title,
            FilledBlanks = JsonSerializer.Serialize(filledBlanks),
            FinalText = finalText,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.SaveCompletedStoryAsync(completed);
    }

    public async Task<List<CompletedStory>> GetCompletedStoriesAsync()
    {
        return await _repository.GetCompletedStoriesAsync();
    }

    public async Task DeleteCompletedStoryAsync(int id)
    {
        await _repository.DeleteCompletedStoryAsync(id);
    }

    private async Task SeedStoriesAsync()
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync("stories.json");
        using var reader = new System.IO.StreamReader(stream);
        var json = await reader.ReadToEndAsync();
        var storyDtos = JsonSerializer.Deserialize<List<StoryDto>>(json);

        if (storyDtos is null || storyDtos.Count == 0)
            return;

        foreach (var dto in storyDtos)
        {
            var story = new Story
            {
                Id = dto.Id,
                Title = dto.Title,
                Category = dto.Category,
                Template = dto.Template
            };

            await _repository.InsertStoryAsync(story);

            foreach (var blankDto in dto.Blanks)
            {
                var blank = new StoryBlank
                {
                    StoryId = story.Id,
                    Position = blankDto.Position,
                    Hint = blankDto.Hint,
                    PartOfSpeech = blankDto.PartOfSpeech
                };
                await _repository.InsertBlankAsync(blank);
            }
        }
    }

    private class StoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Template { get; set; } = string.Empty;
        public List<BlankDto> Blanks { get; set; } = new();
    }

    private class BlankDto
    {
        public int Position { get; set; }
        public string Hint { get; set; } = string.Empty;
        public string PartOfSpeech { get; set; } = string.Empty;
    }
}