using MadLibsApp.Data;
using MadLibsApp.Models;
using SQLite;

namespace MadLibsApp.Tests.Data;

public class DatabaseServiceTests
{
    [Fact]
    public async Task Constructor_WithTestConnection_ReturnsSameConnection()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();

         // Act
        var service = new DatabaseService(connection);
        var retrieved = await service.GetConnectionAsync();

         // Assert
        retrieved.Should().BeSameAs(connection);
      }

    [Fact]
    public async Task GetConnectionAsync_ReturnsValidConnection()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var service = new DatabaseService(connection);

         // Act
        var retrieved = await service.GetConnectionAsync();

         // Assert
        retrieved.Should().NotBeNull();
        retrieved.Should().BeOfType<SQLiteAsyncConnection>();
      }

    [Fact]
    public async Task GetConnectionAsync_ConnectionHasTables()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var service = new DatabaseService(connection);

         // Act
        var retrieved = await service.GetConnectionAsync();

         // Assert - verify tables exist by attempting a count query
        var storyCount = await retrieved.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM stories");
        storyCount.Should().Be(0);
      }

    [Fact]
    public async Task GetConnectionAsync_CanInsertStory()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var service = new DatabaseService(connection);
        var retrieved = await service.GetConnectionAsync();

         // Act
        var story = new Story { Title = "Test", Category = "Animals" };
        var rowsAffected = await retrieved.InsertAsync(story);

         // Assert
        rowsAffected.Should().BeGreaterThan(0);
      }

    [Fact]
    public async Task InitializeAsync_WithTestConnection_DoesNotThrow()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var service = new DatabaseService(connection);

         // Act & Assert - should not throw
        await service.InitializeAsync();
      }

    [Fact]
    public async Task InitializeAsync_DoesNotChangeTestConnection()
      {
         // Arrange
        var connection = await TestDatabase.CreateConnectionAsync();
        var service = new DatabaseService(connection);

         // Act
        await service.InitializeAsync();
        var retrieved = await service.GetConnectionAsync();

         // Assert
        retrieved.Should().BeSameAs(connection);
      }
}
