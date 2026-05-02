using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Teacher;

namespace SchoolManagement.Desktop.Views.Teacher;

public partial class EventsReadView : UserControl
{
    public EventsReadView(EventsReadViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
