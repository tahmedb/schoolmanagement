using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class LeaveApplicationsView : UserControl
{
    public LeaveApplicationsView(LeaveApplicationsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
