using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class SchoolDressKitView : UserControl
{
    public SchoolDressKitView(SchoolDressKitViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
