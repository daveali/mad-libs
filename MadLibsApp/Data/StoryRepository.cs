namespace MadLibsApp.Data;

using Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

public class StoryRepository(SQLiteAsyncConnection database)
{
    // Stories
    public async Task<List<Story>> GetStoriesAsync()
    {
        var stories = await database.Table<Story>().ToListAsync().ConfigureAwait(false);
        foreach (var story in stories) story.Blanks = await GetBlanksForStoryAsync(story.Id).ConfigureAwait(false);
        return stories;
    }

    public async Task<Story?> GetStoryAsync(int id)
    {
        var story = await database.Table<Story>().Where(s => s.Id == id).FirstOrDefaultAsync().ConfigureAwait(false);
        if (story is not null) story.Blanks = await GetBlanksForStoryAsync(story.Id).ConfigureAwait(false);
        return story;
    }

    public async Task<List<Story>> GetStoriesByCategoryAsync(string category)
    {
        var stories = await database.Table<Story>().Where(s => s.Category == category).ToListAsync()
            .ConfigureAwait(false);
        foreach (var story in stories) story.Blanks = await GetBlanksForStoryAsync(story.Id).ConfigureAwait(false);
        return stories;
    }

    public async Task<int> InsertStoryAsync(Story story)
    {
        return await database.InsertAsync(story).ConfigureAwait(false);
    }

    // Blanks
    public async Task<List<StoryBlank>> GetBlanksForStoryAsync(int storyId)
    {
        return await database.Table<StoryBlank>()
            .Where(b => b.StoryId == storyId)
            .OrderBy(b => b.Position)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<int> InsertBlankAsync(StoryBlank blank)
    {
        return await database.InsertAsync(blank).ConfigureAwait(false);
    }

    // Completed Stories
    public async Task<List<CompletedStory>> GetCompletedStoriesAsync()
    {
        return await database.Table<CompletedStory>()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<CompletedStory?> GetCompletedStoryAsync(int id)
    {
        return await database.Table<CompletedStory>().Where(s => s.Id == id).FirstOrDefaultAsync()
            .ConfigureAwait(false);
    }

    public async Task<int> SaveCompletedStoryAsync(CompletedStory story)
    {
        return await database.InsertAsync(story).ConfigureAwait(false);
    }

    public async Task<int> DeleteCompletedStoryAsync(int id)
    {
        return await database.DeleteAsync<CompletedStory>(id).ConfigureAwait(false);
    }

    // Utility
    public async Task<bool> HasStoriesAsync()
    {
        var count = await database.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM stories").ConfigureAwait(false);
        return count > 0;
    }
}