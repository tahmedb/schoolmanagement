using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class BusDetailManageView : UserControl
{
    public BusDetailManageView(BusDetailManageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
