using System;
using System.Threading.Tasks;
using MadLibsApp.Models;
using SQLite;

namespace MadLibsApp.Tests.Data;

public static class TestDatabase
{
    public static async Task<SQLiteAsyncConnection> CreateConnectionAsync()
     {
        var conn = new SQLiteAsyncConnection($"file:memdb{Guid.NewGuid()}?mode=memory&cache=private");
        await conn.CreateTableAsync<Story>();
        await conn.CreateTableAsync<StoryBlank>();
        await conn.CreateTableAsync<CompletedStory>();
        return conn;
     }
}
