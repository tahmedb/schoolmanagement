using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class AttendanceView : UserControl
{
    public AttendanceView(AttendanceViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
