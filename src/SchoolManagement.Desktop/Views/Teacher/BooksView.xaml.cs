using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class BooksView : UserControl
{
    public BooksView(BooksViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
