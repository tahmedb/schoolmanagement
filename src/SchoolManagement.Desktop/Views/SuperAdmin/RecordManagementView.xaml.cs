using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class RecordManagementView : UserControl
{
    public RecordManagementView(RecordManagementViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
