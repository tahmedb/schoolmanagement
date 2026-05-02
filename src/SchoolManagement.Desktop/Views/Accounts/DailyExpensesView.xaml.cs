using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Accounts;

namespace SchoolManagement.Desktop.Views.Accounts;

public partial class DailyExpensesView : UserControl
{
    public DailyExpensesView(DailyExpensesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
