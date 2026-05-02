using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Principal;

namespace SchoolManagement.Desktop.Views.Principal;

public partial class BirthdayGreetingView : UserControl
{
    public BirthdayGreetingView(BirthdayGreetingViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
