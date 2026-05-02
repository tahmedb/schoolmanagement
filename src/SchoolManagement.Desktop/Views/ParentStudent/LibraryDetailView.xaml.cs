using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class LibraryDetailView : UserControl
{
    public LibraryDetailView(LibraryDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
