using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class AttendanceView : UserControl
{
    public AttendanceView(AttendanceViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
