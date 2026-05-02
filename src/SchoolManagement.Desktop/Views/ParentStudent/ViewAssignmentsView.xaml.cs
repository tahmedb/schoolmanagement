using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ViewAssignmentsView : UserControl
{
    public ViewAssignmentsView(ViewAssignmentsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
