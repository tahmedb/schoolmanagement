using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class LeaveApplicationView : UserControl
{
    public LeaveApplicationView(LeaveApplicationViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
