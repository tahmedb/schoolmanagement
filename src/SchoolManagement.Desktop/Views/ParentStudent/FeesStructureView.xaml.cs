using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class FeesStructureView : UserControl
{
    public FeesStructureView(FeesStructureViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
