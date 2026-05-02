using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class ExamScheduleReadView : UserControl
{
    public ExamScheduleReadView(ExamScheduleReadViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
