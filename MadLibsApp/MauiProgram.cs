using Microsoft.Extensions.Logging;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using MadLibsApp.Views;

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
				fonts.AddFont("OpenSans-Medium.ttf", "OpenSansMedium");
			})
			.RegisterMauiServices()
			.RegisterMauiViewModels()
			.RegisterMauiViews()
#if DEBUG
			.AddDebugLogging();
#endif

		return builder.Build();
	}

	private static MauiAppBuilder RegisterMauiServices(this MauiAppBuilder builder)
	{
		builder.Services.AddSingleton<IStoryService, StoryService>();
		builder.Services.AddSingleton<IExportService, ExportService>();
		return builder;
	}

	private static MauiAppBuilder RegisterMauiViewModels(this MauiAppBuilder builder)
	{
		builder.Services.AddSingleton<StoryListViewModel>();
		builder.Services.AddTransient<PlayStoryViewModel>();
		builder.Services.AddTransient<ResultViewModel>();
		return builder;
	}

	private static MauiAppBuilder RegisterMauiViews(this MauiAppBuilder builder)
	{
		builder.Services.AddSingleton<StoryListPage>();
		builder.Services.AddTransient<PlayStoryPage>();
		builder.Services.AddTransient<ResultPage>();
		return builder;
	}

	private static MauiAppBuilder AddDebugLogging(this MauiAppBuilder builder)
	{
		builder.Logging.AddDebug();
		return builder;
	}
}
