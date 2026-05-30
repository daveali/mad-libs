using System;
using System.Threading.Tasks;

namespace MadLibsApp.Services;

public class MauiNavigationService : INavigationService
{
    public Task NavigateToAsync(string route)
    {
        if (Shell.Current is null)
            throw new InvalidOperationException(
                "Shell.Current is not available. Ensure navigation occurs after app initialization.");

        return Shell.Current.GoToAsync(route);
    }
}