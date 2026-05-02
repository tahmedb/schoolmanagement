using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class SiteAdminsView : UserControl
{
    public SiteAdminsView(SiteAdminsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
