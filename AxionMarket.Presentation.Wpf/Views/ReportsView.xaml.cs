using System.Windows;
using System.Windows.Controls;

namespace AxionMarket.Presentation.Wpf.Views;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ReportsViewModel vm && vm.LoadReportsCommand.CanExecute(null))
        {
            await vm.LoadReportsCommand.ExecuteAsync(null);
        }
    }
}
