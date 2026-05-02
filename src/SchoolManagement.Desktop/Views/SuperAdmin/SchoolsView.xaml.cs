using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class SchoolsView : UserControl
{
    public SchoolsView(SchoolsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
