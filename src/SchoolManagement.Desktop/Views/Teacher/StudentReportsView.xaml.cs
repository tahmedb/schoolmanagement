using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class StudentReportsView : UserControl
{
    public StudentReportsView(StudentReportsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
