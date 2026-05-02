using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.ParentStudent;

namespace SchoolManagement.Desktop.Views.ParentStudent;

public partial class TimeTableReadView : UserControl
{
    public TimeTableReadView(TimeTableReadViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
