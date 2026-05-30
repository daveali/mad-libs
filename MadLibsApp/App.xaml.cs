using MadLibsApp.Data;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using MadLibsApp.Views;

namespace MadLibsApp;

public partial class App : Application
{
    public IServiceProvider? ServiceProvider { get; private set; }

    public App()
    {
        InitializeComponent();
    }

    protected override void OnStart()
    {
        base.OnStart();
        AsyncHelper.SafeFireAndForget(InitializeAsync());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    private static async Task InitializeAsync()
    {
        try
        {
            await DatabaseService.Instance.InitializeAsync();
        }
        catch
        {
            // Database initialization failure — app will degrade gracefully
        }
    }
}

// Extension to safely fire-and-forget async calls in lifecycle methods
internal static class AsyncHelper
{
    private static readonly TaskFactory TaskFactory = new(CancellationToken.None,
        TaskCreationOptions.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);

    public static void SafeFireAndForget(this Task task, bool logException = false)
    {
        if (task is null) return;

        task.ContinueWith(t =>
            {
                if (logException && t.Exception is not null)
                    System.Diagnostics.Debug.WriteLine(t.Exception.InnerException?.Message);
            },
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }
}