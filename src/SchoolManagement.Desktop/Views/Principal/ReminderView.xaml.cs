using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class ReminderView : UserControl
{
    public ReminderView(ReminderViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
