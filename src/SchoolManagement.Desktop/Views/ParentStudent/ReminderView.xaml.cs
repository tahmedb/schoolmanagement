using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ReminderView : UserControl
{
    public ReminderView(ReminderViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
