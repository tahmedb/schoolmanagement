using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class TeacherAttendanceView : UserControl
{
    public TeacherAttendanceView(TeacherAttendanceViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
