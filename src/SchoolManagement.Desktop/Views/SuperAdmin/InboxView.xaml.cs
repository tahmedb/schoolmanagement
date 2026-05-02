using System.Windows.Input;
using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class InboxView : UserControl
{
    public InboxView(InboxViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        InputBindings.Add(new KeyBinding
        {
            Key = Key.F5,
            Command = viewModel.LoadInboxCommand
        });
        InputBindings.Add(new KeyBinding
        {
            Key = Key.N,
            Modifiers = ModifierKeys.Control,
            Command = viewModel.ShowComposeCommand
        });

        MessageBodyBox.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                e.Handled = true;
                if (viewModel.SendMessageCommand.CanExecute(null))
                    viewModel.SendMessageCommand.Execute(null);
            }
        };
    }
}
