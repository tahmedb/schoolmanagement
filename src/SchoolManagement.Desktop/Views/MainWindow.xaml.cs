using System.Windows;
using System.Windows.Input;
using SchoolManagement.Desktop.ViewModels;

namespace SchoolManagement.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        InputBindings.Add(new KeyBinding
        {
            Key = Key.L,
            Modifiers = ModifierKeys.Control | ModifierKeys.Shift,
            Command = viewModel.LogoutCommand
        });
    }
}
