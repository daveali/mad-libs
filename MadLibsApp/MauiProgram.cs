using Microsoft.Extensions.Logging;
using MadLibsApp.Data;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using MadLibsApp.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using SQLite;

namespace MadLibsApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .RegisterServices()
            .RegisterViewModels()
            .RegisterViews()
            .AddDebugLogging();

        return builder.Build();
    }

    private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        // Lazy database connection to avoid sync-over-async deadlocks on the UI thread.
        // ConfigureAwait(false) is used throughout DatabaseService so continuations
        // run on a thread-pool thread and never resume on the UI context.
        var database = new Lazy<SQLiteAsyncConnection>(() =>
            DatabaseService.Instance.GetConnectionAsync()
                .GetAwaiter().GetResult());

        builder.Services.AddSingleton<SQLiteAsyncConnection>(_ => database.Value);
        builder.Services.AddSingleton<IStoryService, StoryService>();
        builder.Services.AddSingleton<IExportService, ExportService>();
        return builder;
    }

    private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<StoryListViewModel>();
        builder.Services.AddTransient<PlayStoryViewModel>();
        builder.Services.AddTransient<ResultViewModel>();
        return builder;
    }

    private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<StoryListPage>();
        builder.Services.AddTransient<PlayStoryPage>();
        builder.Services.AddTransient<ResultPage>();
        return builder;
    }

    private static MauiAppBuilder AddDebugLogging(this MauiAppBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddDebug();
        return builder;
    }
}