using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class SubjectsView : UserControl
{
    public SubjectsView(SubjectsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
