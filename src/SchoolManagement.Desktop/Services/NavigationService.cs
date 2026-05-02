using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace SchoolManagement.Desktop.Services;

public class NavigationService : INavigationService
{
    private readonly Stack<UserControl> _history = new();

    public event Action<UserControl>? NavigationChanged;

    public void NavigateTo(UserControl view)
    {
        _history.Push(view);
        NavigationChanged?.Invoke(view);
    }

    public void NavigateToDashboard()
    {
        _history.Clear();
        var view = App.ServiceProvider.GetRequiredService<Views.DashboardView>();
        NavigationChanged?.Invoke(view);
    }

    public void GoBack()
    {
        if (_history.Count > 1)
        {
            _history.Pop();
            var previous = _history.Peek();
            NavigationChanged?.Invoke(previous);
        }
    }
}
