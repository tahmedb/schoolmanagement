using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Accounts;

namespace SchoolManagement.Desktop.Views.Accounts;

public partial class SalariesView : UserControl
{
    public SalariesView(SalariesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
