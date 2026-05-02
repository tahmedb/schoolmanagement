using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class FeesDetailView : UserControl
{
    public FeesDetailView(FeesDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
