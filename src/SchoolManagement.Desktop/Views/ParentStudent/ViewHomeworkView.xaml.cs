using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ViewHomeworkView : UserControl
{
    public ViewHomeworkView(ViewHomeworkViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
