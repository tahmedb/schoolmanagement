using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class MarksView : UserControl
{
    public MarksView(MarksViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
