using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class HolidaysView : UserControl
{
    public HolidaysView(HolidaysViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
