using System.Windows;
using System.Windows.Controls;

namespace AxionMarket.Presentation.Wpf.Views;

public partial class PurchasesView : UserControl
{
    public PurchasesView()
    {
        InitializeComponent();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.PurchasesViewModel vm && vm.LoadDataCommand.CanExecute(null))
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}
