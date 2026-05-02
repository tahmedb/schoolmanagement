using System.Windows.Controls;

namespace SchoolManagement.Desktop.Services;

public interface INavigationService
{
    void NavigateTo(UserControl view);
    void NavigateToDashboard();
    void GoBack();
    event Action<UserControl>? NavigationChanged;
}
