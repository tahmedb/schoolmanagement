using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class StudentDetailView : UserControl
{
    public StudentDetailView(StudentDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
