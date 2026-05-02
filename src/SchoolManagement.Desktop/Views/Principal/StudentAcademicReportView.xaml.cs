using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class StudentAcademicReportView : UserControl
{
    public StudentAcademicReportView(StudentAcademicReportViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
