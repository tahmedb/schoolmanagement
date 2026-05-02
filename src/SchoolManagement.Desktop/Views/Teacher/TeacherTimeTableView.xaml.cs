using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class TeacherTimeTableView : UserControl
{
    public TeacherTimeTableView(TeacherTimeTableViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
