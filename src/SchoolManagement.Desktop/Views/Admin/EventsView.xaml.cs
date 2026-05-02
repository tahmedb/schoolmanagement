using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class EventsView : UserControl
{
    public EventsView(EventsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
