using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class SuppliersViewModel : ObservableObject
{
    private readonly ISupplierService _supplierService;

    public ObservableCollection<Supplier> Suppliers { get; } = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string taxId = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private string paymentTerms = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand CreateCommand { get; }

    public SuppliersViewModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CreateCommand = new AsyncRelayCommand(CreateAsync);
    }

    private async Task LoadAsync()
    {
        Suppliers.Clear();
        var result = await _supplierService.GetSuppliersAsync(string.Empty, CancellationToken.None);
        if (!result.Succeeded || result.Value is null)
        {
            StatusMessage = result.Message;
            return;
        }

        foreach (var supplier in result.Value)
        {
            Suppliers.Add(supplier);
        }

        StatusMessage = string.Format(Properties.Resources.SuppliersLoadedFormat, Suppliers.Count);
    }

    private async Task CreateAsync()
    {
        var supplier = new Supplier
        {
            Name = Name,
            TaxId = TaxId,
            Email = Email,
            Phone = Phone,
            Address = Address,
            PaymentTerms = PaymentTerms
        };

        var result = await _supplierService.CreateAsync(supplier, CancellationToken.None);
        StatusMessage = result.Message;
        if (result.Succeeded && result.Value is not null)
        {
            Suppliers.Add(result.Value);
            Name = string.Empty;
            TaxId = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            PaymentTerms = string.Empty;
        }
    }
}
