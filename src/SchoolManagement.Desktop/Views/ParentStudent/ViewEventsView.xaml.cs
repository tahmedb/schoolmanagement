using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ViewEventsView : UserControl
{
    public ViewEventsView(ViewEventsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
