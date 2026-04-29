namespace MadLibsApp.Services;

using MadLibsApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IStoryService
{
    Task InitializeAsync();
    Task<List<Story>> GetStoriesAsync();
    Task<Story?> GetStoryAsync(int id);
    Task<List<Story>> GetStoriesByCategoryAsync(string category);
    Task<List<string>> GetCategoriesAsync();
    Task SaveCompletedStoryAsync(int storyId, string title, Dictionary<int, string> filledBlanks, string finalText);
    Task<List<CompletedStory>> GetCompletedStoriesAsync();
    Task DeleteCompletedStoryAsync(int id);
}