using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Dashboard;

namespace SchoolManagement.Desktop.Views;

public partial class DashboardView : UserControl
{
    public DashboardView(DashboardViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
