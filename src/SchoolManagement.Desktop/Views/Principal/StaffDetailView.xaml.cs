using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class StaffDetailView : UserControl
{
    public StaffDetailView(StaffDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
