using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class LibraryView : UserControl
{
    public LibraryView(LibraryViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
