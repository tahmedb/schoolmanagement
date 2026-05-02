using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class QuestionsView : UserControl
{
    public QuestionsView(QuestionsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
