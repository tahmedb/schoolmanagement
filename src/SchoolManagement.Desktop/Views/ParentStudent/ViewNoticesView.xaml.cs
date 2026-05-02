using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ViewNoticesView : UserControl
{
    public ViewNoticesView(ViewNoticesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
