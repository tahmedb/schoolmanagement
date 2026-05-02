using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class AlertsView : UserControl
{
    public AlertsView(AlertsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
