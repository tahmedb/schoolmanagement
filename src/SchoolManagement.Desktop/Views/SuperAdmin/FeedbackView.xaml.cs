using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop.Views.SuperAdmin;

public partial class FeedbackView : UserControl
{
    public FeedbackView(FeedbackViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
