using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class SiteMenusView : UserControl
{
    public SiteMenusView(SiteMenusViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
