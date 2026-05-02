using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class BusScheduleView : UserControl
{
    public BusScheduleView(BusScheduleViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
