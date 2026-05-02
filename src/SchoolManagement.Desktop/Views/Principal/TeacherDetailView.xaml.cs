using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class TeacherDetailView : UserControl
{
    public TeacherDetailView(TeacherDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
