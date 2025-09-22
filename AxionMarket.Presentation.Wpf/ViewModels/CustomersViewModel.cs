using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    private readonly ICustomerService _customerService;

    public ObservableCollection<Customer> Customers { get; } = new();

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
    private decimal creditLimit;

    [ObservableProperty]
    private decimal discountRate;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand CreateCommand { get; }

    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CreateCommand = new AsyncRelayCommand(CreateAsync);
    }

    private async Task LoadAsync()
    {
        Customers.Clear();
        var result = await _customerService.GetCustomersAsync(string.Empty, CancellationToken.None);
        if (!result.Succeeded || result.Value is null)
        {
            StatusMessage = result.Message;
            return;
        }

        foreach (var customer in result.Value)
        {
            Customers.Add(customer);
        }

        StatusMessage = string.Format(Properties.Resources.CustomersLoadedFormat, Customers.Count);
    }

    private async Task CreateAsync()
    {
        var customer = new Customer
        {
            Name = Name,
            TaxId = TaxId,
            Email = Email,
            Phone = Phone,
            Address = Address,
            CreditLimit = CreditLimit,
            DiscountRate = DiscountRate,
            DefaultPaymentMethod = PaymentMethod.Cash
        };

        var result = await _customerService.CreateAsync(customer, CancellationToken.None);
        StatusMessage = result.Message;
        if (result.Succeeded && result.Value is not null)
        {
            Customers.Add(result.Value);
            Name = string.Empty;
            TaxId = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            CreditLimit = 0;
            DiscountRate = 0;
        }
    }
}
