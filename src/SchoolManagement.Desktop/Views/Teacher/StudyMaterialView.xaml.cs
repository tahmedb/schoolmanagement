using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class StudyMaterialView : UserControl
{
    public StudyMaterialView(StudyMaterialViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
