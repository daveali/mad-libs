using System.Threading.Tasks;

namespace MadLibsApp.Services;

public interface INavigationService
{
    Task NavigateToAsync(string route);
}
