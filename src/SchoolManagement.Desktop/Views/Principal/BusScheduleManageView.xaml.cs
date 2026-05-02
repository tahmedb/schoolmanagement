using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class BusScheduleManageView : UserControl
{
    public BusScheduleManageView(BusScheduleManageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
