using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    private readonly IProductService _productService;

    public ObservableCollection<Product> Products { get; } = new();

    [ObservableProperty]
    private string sku = string.Empty;

    [ObservableProperty]
    private string barcode = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private decimal price1 = 0m;

    [ObservableProperty]
    private decimal vatRate = 21m;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand CreateCommand { get; }

    public ProductsViewModel(IProductService productService)
    {
        _productService = productService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CreateCommand = new AsyncRelayCommand(CreateAsync);
    }

    private async Task LoadAsync()
    {
        Products.Clear();
        var result = await _productService.SearchAsync(string.Empty, CancellationToken.None);
        if (!result.Succeeded || result.Value is null)
        {
            StatusMessage = result.Message;
            return;
        }

        foreach (var product in result.Value)
        {
            Products.Add(new Product
            {
                Id = product.Id,
                Sku = product.Sku,
                Barcode = product.Barcode,
                Description = product.Description,
                Price1 = product.Price1,
                Price2 = product.Price2,
                Price3 = product.Price3,
                VatRate = product.VatRate
            });
        }

        StatusMessage = string.Format(Properties.Resources.ProductsLoadedFormat, Products.Count);
    }

    private async Task CreateAsync()
    {
        var product = new Product
        {
            Sku = string.IsNullOrWhiteSpace(Sku) ? Guid.NewGuid().ToString("N").Substring(0, 8) : Sku,
            Barcode = string.IsNullOrWhiteSpace(Barcode) ? Sku : Barcode,
            Description = Description,
            Price1 = Price1,
            Price2 = Price1,
            Price3 = Price1,
            VatRate = VatRate,
            CostPrice = Price1 * 0.7m,
            CategoryId = null
        };

        var result = await _productService.CreateAsync(product, CancellationToken.None);
        StatusMessage = result.Message;
        if (result.Succeeded && result.Value is not null)
        {
            Products.Add(result.Value);
            Sku = string.Empty;
            Barcode = string.Empty;
            Description = string.Empty;
            Price1 = 0;
            VatRate = 21m;
        }
    }
}
