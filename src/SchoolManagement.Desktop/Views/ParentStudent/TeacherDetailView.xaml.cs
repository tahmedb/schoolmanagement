using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class TeacherDetailView : UserControl
{
    public TeacherDetailView(TeacherDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
