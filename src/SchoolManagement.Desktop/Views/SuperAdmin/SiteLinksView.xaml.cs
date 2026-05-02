using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class SiteLinksView : UserControl
{
    public SiteLinksView(SiteLinksViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
