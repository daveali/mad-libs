using System;
using System.IO;
using System.Threading.Tasks;

namespace MadLibsApp.Data;

using Microsoft.Maui.Storage;
using SQLite;
using Models;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;
    private static DatabaseService? _instance;
    private readonly SQLiteAsyncConnection? _testConnection;

    public static DatabaseService Instance => _instance ??= new DatabaseService();

    public DatabaseService()
    {
    }

    internal DatabaseService(SQLiteAsyncConnection connection)
    {
        _testConnection = connection;
    }

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null) return _database;

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "madlibs.db");
        var dir = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

        _database = new SQLiteAsyncConnection(databasePath);

        await _database.CreateTableAsync<Story>().ConfigureAwait(false);
        await _database.CreateTableAsync<StoryBlank>().ConfigureAwait(false);
        await _database.CreateTableAsync<CompletedStory>().ConfigureAwait(false);

        return _database;
    }

    public async Task InitializeAsync()
    {
        await GetConnectionAsync().ConfigureAwait(false);
    }

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_testConnection != null) return _testConnection;

        return await GetDatabaseAsync().ConfigureAwait(false);
    }
}

// Factory for creating a test database connection
public static class TestDatabase
{
    public static async Task<SQLiteAsyncConnection> CreateConnectionAsync()
    {
        var conn = new SQLiteAsyncConnection($"file:memdb{Guid.NewGuid()}?mode=memory&cache=private");
        await conn.CreateTableAsync<Story>().ConfigureAwait(false);
        await conn.CreateTableAsync<StoryBlank>().ConfigureAwait(false);
        await conn.CreateTableAsync<CompletedStory>().ConfigureAwait(false);
        return conn;
    }
}