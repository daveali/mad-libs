using MadLibsApp.Views;

namespace MadLibsApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(PlayStoryPage), typeof(PlayStoryPage));
        Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
    }
}