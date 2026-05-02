using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class AssignmentsView : UserControl
{
    public AssignmentsView(AssignmentsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
