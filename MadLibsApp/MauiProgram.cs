using Microsoft.Extensions.Logging;
using MadLibsApp.Services;
using MadLibsApp.ViewModels;
using MadLibsApp.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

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

	extension(MauiAppBuilder builder)
	{
		private MauiAppBuilder RegisterMauiServices()
		{
			builder.Services.AddSingleton<IStoryService, StoryService>();
			builder.Services.AddSingleton<IExportService, ExportService>();
			return builder;
		}

		private MauiAppBuilder RegisterMauiViewModels()
		{
			builder.Services.AddSingleton<StoryListViewModel>();
			builder.Services.AddTransient<PlayStoryViewModel>();
			builder.Services.AddTransient<ResultViewModel>();
			return builder;
		}

		private MauiAppBuilder RegisterMauiViews()
		{
			builder.Services.AddSingleton<StoryListPage>();
			builder.Services.AddTransient<PlayStoryPage>();
			builder.Services.AddTransient<ResultPage>();
			return builder;
		}

		private MauiAppBuilder AddDebugLogging()
		{
			builder.Logging.AddDebug();
			return builder;
		}
	}
}
