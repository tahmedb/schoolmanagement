using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class TutorialNotesView : UserControl
{
    public TutorialNotesView(TutorialNotesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
