using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class HomeworkView : UserControl
{
    public HomeworkView(HomeworkViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
