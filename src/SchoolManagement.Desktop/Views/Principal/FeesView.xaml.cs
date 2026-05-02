using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class FeesView : UserControl
{
    public FeesView(FeesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
