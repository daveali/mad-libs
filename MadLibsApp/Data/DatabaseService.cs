namespace MadLibsApp.Data;

using Microsoft.Maui.Storage;
using SQLite;
using MadLibsApp.Models;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;
    private static DatabaseService? _instance;

    public static DatabaseService Instance => _instance ??= new DatabaseService();

    private DatabaseService() { }

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null)
            return _database;

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "madlibs.db");
        _database = new SQLiteAsyncConnection(databasePath);

        await _database.CreateTableAsync<Story>();
        await _database.CreateTableAsync<StoryBlank>();
        await _database.CreateTableAsync<CompletedStory>();

        return _database;
    }

    public async Task InitializeAsync()
    {
        await GetDatabaseAsync();
    }

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        return await GetDatabaseAsync();
    }
}