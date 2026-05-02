using System.Windows.Controls;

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
        NavigationChanged?.Invoke(new Views.LoginView());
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
