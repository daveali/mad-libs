using Microsoft.Extensions.Logging;

namespace MadLibsApp.Tests.TestMocks;

/// <summary>
/// A mock implementation of ILogger for unit testing purposes.
/// This prevents compilation errors when StoryService requires an ILogger dependency.
/// </summary>
public class MockLogger<T> : ILogger<T>
{
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        // No-op: Do nothing for testing purposes.
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        // Always return true to satisfy ILogger<T> contract
        return true;
    }

    public IDisposable BeginScope<TState>(TState state) where TState : notnull
    {
        // Return a null scope to satisfy the interface contract
        return null!;
    }
}