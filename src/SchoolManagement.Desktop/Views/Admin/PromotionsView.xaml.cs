using System.Windows.Controls;
using SchoolManagement.Desktop.ViewModels.Admin;

namespace SchoolManagement.Desktop.Views.Admin;

public partial class PromotionsView : UserControl
{
    public PromotionsView(PromotionsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
