using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class ClassesView : UserControl
{
    public ClassesView(ClassesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
