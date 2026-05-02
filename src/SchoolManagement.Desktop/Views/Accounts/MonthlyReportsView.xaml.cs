using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Accounts;

namespace SchoolManagement.Desktop.Views.Accounts;

public partial class MonthlyReportsView : UserControl
{
    public MonthlyReportsView(MonthlyReportsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
