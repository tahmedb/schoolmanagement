using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class NoticesView : UserControl
{
    public NoticesView(NoticesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
