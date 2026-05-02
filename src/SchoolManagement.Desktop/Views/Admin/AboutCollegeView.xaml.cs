using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class AboutCollegeView : UserControl
{
    public AboutCollegeView(AboutCollegeViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
