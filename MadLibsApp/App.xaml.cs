using MadLibsApp.Services;
using MadLibsApp.Views;

namespace MadLibsApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override async void OnStart()
	{
		base.OnStart();

		// Lazy initialization of the database happens when the service is first used
		MainPage = new AppShell();
	}
}