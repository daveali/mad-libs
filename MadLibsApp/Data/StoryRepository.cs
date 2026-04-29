namespace MadLibsApp.Data;

using MadLibsApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public class StoryRepository
{
    private readonly SQLiteAsyncConnection _database;

    // Parameterless constructor for simple scenarios (use only in initialization code)
    // WARNING: This uses sync-over-async and should only be called during app startup
    public StoryRepository() : this(DatabaseService.Instance.GetConnectionAsync().GetAwaiter().GetResult()) { }

    // Primary constructor for proper async initialization
    public StoryRepository(SQLiteAsyncConnection database)
    {
        _database = database;
    }

    // Stories
    public async Task<List<Story>> GetStoriesAsync()
    {
        var stories = await _database.Table<Story>().ToListAsync();
        foreach (var story in stories)
        {
            story.Blanks = await GetBlanksForStoryAsync(story.Id);
        }
        return stories;
    }

    public async Task<Story?> GetStoryAsync(int id)
    {
        var story = await _database.Table<Story>().Where(s => s.Id == id).FirstOrDefaultAsync();
        if (story is not null)
        {
            story.Blanks = await GetBlanksForStoryAsync(story.Id);
        }
        return story;
    }

    public async Task<List<Story>> GetStoriesByCategoryAsync(string category)
    {
        var stories = await _database.Table<Story>().Where(s => s.Category == category).ToListAsync();
        foreach (var story in stories)
        {
            story.Blanks = await GetBlanksForStoryAsync(story.Id);
        }
        return stories;
    }

    public async Task<int> InsertStoryAsync(Story story)
    {
        return await _database.InsertAsync(story);
    }

    // Blanks
    public async Task<List<StoryBlank>> GetBlanksForStoryAsync(int storyId)
    {
        return await _database.Table<StoryBlank>()
            .Where(b => b.StoryId == storyId)
            .OrderBy(b => b.Position)
            .ToListAsync();
    }

    public async Task<int> InsertBlankAsync(StoryBlank blank)
    {
        return await _database.InsertAsync(blank);
    }

    // Completed Stories
    public async Task<List<CompletedStory>> GetCompletedStoriesAsync()
    {
        return await _database.Table<CompletedStory>()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<CompletedStory?> GetCompletedStoryAsync(int id)
    {
        return await _database.Table<CompletedStory>().Where(s => s.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveCompletedStoryAsync(CompletedStory story)
    {
        return await _database.InsertAsync(story);
    }

    public async Task<int> DeleteCompletedStoryAsync(int id)
    {
        return await _database.DeleteAsync<CompletedStory>(id);
    }

    // Utility
    public async Task<bool> HasStoriesAsync()
    {
        var count = await _database.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM stories");
        return count > 0;
    }
}