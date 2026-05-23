using MadLibsApp.Services;
using MadLibsApp.Views;

namespace MadLibsApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}
	
	protected override Window CreateWindow(IActivationState? activationState)
	{
		// This is where you now define your root page
		return new Window(new AppShell());
	}
}