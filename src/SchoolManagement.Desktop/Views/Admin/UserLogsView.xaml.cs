using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class UserLogsView : UserControl
{
    public UserLogsView(UserLogsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
