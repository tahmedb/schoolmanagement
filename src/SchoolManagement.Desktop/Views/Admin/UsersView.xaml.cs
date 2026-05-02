using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class UsersView : UserControl
{
    public UsersView(UsersViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
