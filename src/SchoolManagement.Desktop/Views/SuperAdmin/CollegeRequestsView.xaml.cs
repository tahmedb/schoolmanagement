using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class CollegeRequestsView : UserControl
{
    public CollegeRequestsView(CollegeRequestsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
