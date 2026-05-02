using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Accounts;

namespace SchoolManagement.Desktop.Views.Accounts;

public partial class StudentFeesView : UserControl
{
    public StudentFeesView(StudentFeesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
