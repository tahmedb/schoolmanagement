using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class BusDetailsView : UserControl
{
    public BusDetailsView(BusDetailsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
