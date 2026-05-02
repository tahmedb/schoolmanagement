using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class TimeTableView : UserControl
{
    public TimeTableView(TimeTableViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
