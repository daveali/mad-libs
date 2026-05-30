using MadLibsApp.Data;
using MadLibsApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using MadLibsApp.Services; // Added for File operations
using Microsoft.Extensions.Logging; // Added for proper logging

public class StoryService : IStoryService
{
    private readonly StoryRepository _repository;
    private readonly ILogger<StoryService> _logger; // Dependency injection for logging
    private List<Story>? _cachedStories;
    private Task? _initializationTask;

    public StoryService(SQLiteAsyncConnection database, ILogger<StoryService> logger) // Updated constructor
    {
        _repository = new StoryRepository(database);
        _logger = logger; // Assign logger
    }

    public async Task InitializeAsync()
    {
        if (_initializationTask != null)
        {
            await _initializationTask;
            return;
        }

        _initializationTask = InitializeInternalAsync();
        await _initializationTask;
    }

    private async Task InitializeInternalAsync()
    {
        try
        {
            await DatabaseService.Instance.InitializeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database initialization failed.");
        }

        if (!await _repository.HasStoriesAsync())
        {
            _logger.LogInformation("Database has no stories. Attempting to seed data.");
            await SeedStoriesAsync();
        }
    }

    public async Task<List<Story>> GetStoriesAsync()
    {
        if (_cachedStories is not null)
            return _cachedStories;

        await InitializeAsync();
        _cachedStories = await _repository.GetStoriesAsync();
        _logger.LogInformation("Stories loaded: {Count}", _cachedStories.Count);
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

    public async Task SaveCompletedStoryAsync(int storyId, string title, Dictionary<int, string> filledBlanks,
        string finalText)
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
        List<StoryDto>? storyDtos = null;
        var jsonContent = string.Empty;
        var success = false;

        // --- DEVELOPMENT FALLBACK (Priority 1) ---
        var localFilePath = "stories.json";
        if (File.Exists(localFilePath))
            try
            {
                jsonContent = await File.ReadAllTextAsync(localFilePath);
                storyDtos = JsonSerializer.Deserialize<List<StoryDto>>(jsonContent);
                _logger.LogInformation("Successfully loaded stories from local development file: {FileName}",
                    localFilePath);
                success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read local stories.json.");
            }
        // --- PRODUCTION PATH (Priority 2) ---
        else
            try
            {
                await using var stream = await FileSystem.OpenAppPackageFileAsync("stories.json");
                using var reader = new StreamReader(stream);
                jsonContent = await reader.ReadToEndAsync();
                storyDtos = JsonSerializer.Deserialize<List<StoryDto>>(jsonContent);
                _logger.LogInformation("Successfully loaded stories from application package.");
                success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load stories from app package.");
            }

        if (storyDtos is null || storyDtos.Count == 0 || !success)
        {
            _logger.LogWarning("No stories data could be loaded. Skipping seed.");
            return;
        }

        // --- DB Insertion Logic ---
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