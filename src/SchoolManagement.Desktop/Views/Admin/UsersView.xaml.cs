using System.Windows.Controls;
using System.Windows.Input;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class UsersView : UserControl
{
    private readonly UsersViewModel _viewModel;

    public UsersView(UsersViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        PasswordBox.PasswordChanged += (_, _) =>
        {
            _viewModel.NewPassword = PasswordBox.Password;
        };

        InputBindings.Add(new KeyBinding
        {
            Key = Key.F5,
            Command = viewModel.LoadUsersCommand
        });
    }
}
