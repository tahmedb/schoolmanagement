using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class InboxView : UserControl
{
    public InboxView(InboxViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
