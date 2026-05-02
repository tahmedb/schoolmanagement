using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class BusSchedulesView : UserControl
{
    public BusSchedulesView(BusSchedulesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
