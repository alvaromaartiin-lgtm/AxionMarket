using System.Windows;
using System.Windows.Controls;

namespace AxionMarket.Presentation.Wpf.Views;

public partial class CustomersView : UserControl
{
    public CustomersView()
    {
        InitializeComponent();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.CustomersViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            await vm.LoadCommand.ExecuteAsync(null);
        }
    }
}
