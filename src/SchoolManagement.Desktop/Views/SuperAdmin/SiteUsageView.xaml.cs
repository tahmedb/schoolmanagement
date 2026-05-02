using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class SiteUsageView : UserControl
{
    public SiteUsageView(SiteUsageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
