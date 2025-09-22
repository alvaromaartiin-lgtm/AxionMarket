using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, Type> _viewMap;

    [ObservableProperty]
    private object? currentViewModel;

    public string ApplicationTitle => Properties.Resources.AppTitle;

    public IRelayCommand<string> NavigateCommand { get; }

    public MainWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _viewMap = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
        {
            ["POS"] = typeof(PosViewModel),
            ["Productos"] = typeof(ProductsViewModel),
            ["Clientes"] = typeof(CustomersViewModel),
            ["Proveedores"] = typeof(SuppliersViewModel),
            ["Compras"] = typeof(PurchasesViewModel),
            ["Reportes"] = typeof(ReportsViewModel),
            ["Caja"] = typeof(CashViewModel)
        };

        NavigateCommand = new RelayCommand<string>(Navigate);
        Navigate("POS");
    }

    private void Navigate(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        if (_viewMap.TryGetValue(key, out var viewModelType))
        {
            CurrentViewModel = _serviceProvider.GetRequiredService(viewModelType);
        }
    }
}
