using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ExamDetailsView : UserControl
{
    public ExamDetailsView(ExamDetailsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
