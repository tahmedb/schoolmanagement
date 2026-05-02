using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class QuotaView : UserControl
{
    public QuotaView(QuotaViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
