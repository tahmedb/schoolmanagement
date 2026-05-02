using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class ReportCardView : UserControl
{
    public ReportCardView(ReportCardViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
