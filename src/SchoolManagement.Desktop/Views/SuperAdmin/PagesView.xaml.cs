using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class PagesView : UserControl
{
    public PagesView(PagesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
