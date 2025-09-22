using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Presentation.Wpf.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class PurchasesViewModel : ObservableObject
{
    private readonly IPurchaseService _purchaseService;
    private readonly ISupplierService _supplierService;
    private readonly IProductService _productService;
    private readonly PropertyChangedEventHandler _lineChangedHandler;

    public ObservableCollection<Supplier> Suppliers { get; } = new();
    public ObservableCollection<ProductDto> Products { get; } = new();
    public ObservableCollection<PurchaseLineEntry> Lines { get; } = new();

    [ObservableProperty]
    private Supplier? selectedSupplier;

    [ObservableProperty]
    private ProductDto? selectedProduct;

    [ObservableProperty]
    private decimal subtotal;

    [ObservableProperty]
    private decimal vatTotal;

    [ObservableProperty]
    private decimal total;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand LoadDataCommand { get; }
    public IRelayCommand AddLineCommand { get; }
    public IRelayCommand<PurchaseLineEntry> RemoveLineCommand { get; }
    public IAsyncRelayCommand CreatePurchaseCommand { get; }

    public PurchasesViewModel(IPurchaseService purchaseService, ISupplierService supplierService, IProductService productService)
    {
        _purchaseService = purchaseService;
        _supplierService = supplierService;
        _productService = productService;
        _lineChangedHandler = (_, _) => RecalculateTotals();

        LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
        AddLineCommand = new RelayCommand(AddLine);
        RemoveLineCommand = new RelayCommand<PurchaseLineEntry>(RemoveLine);
        CreatePurchaseCommand = new AsyncRelayCommand(CreatePurchaseAsync);
    }

    private async Task LoadDataAsync()
    {
        Suppliers.Clear();
        Products.Clear();
        var suppliers = await _supplierService.GetSuppliersAsync(string.Empty, CancellationToken.None);
        if (suppliers.Succeeded && suppliers.Value is not null)
        {
            foreach (var supplier in suppliers.Value)
            {
                Suppliers.Add(supplier);
            }
        }

        var products = await _productService.SearchAsync(string.Empty, CancellationToken.None);
        if (products.Succeeded && products.Value is not null)
        {
            foreach (var product in products.Value)
            {
                Products.Add(product);
            }
        }

        StatusMessage = Properties.Resources.PurchasesDataLoaded;
    }

    private void AddLine()
    {
        if (SelectedProduct is null)
        {
            return;
        }

        var line = new PurchaseLineEntry(SelectedProduct.Id, SelectedProduct.Description, SelectedProduct.Price1 * 0.6m, SelectedProduct.VatRate);
        line.PropertyChanged += _lineChangedHandler;
        Lines.Add(line);
        RecalculateTotals();
    }

    private void RemoveLine(PurchaseLineEntry? line)
    {
        if (line is null)
        {
            return;
        }

        line.PropertyChanged -= _lineChangedHandler;
        Lines.Remove(line);
        RecalculateTotals();
    }

    private async Task CreatePurchaseAsync()
    {
        if (SelectedSupplier is null)
        {
            StatusMessage = Properties.Resources.PurchaseWithoutSupplier;
            return;
        }

        if (!Lines.Any())
        {
            StatusMessage = Properties.Resources.PurchaseWithoutLines;
            return;
        }

        var draft = new PurchaseDraftDto(SelectedSupplier.Id,
            Lines.Select(l => new PurchaseLineDto(l.ProductId, l.Quantity, l.UnitCost, l.DiscountRate, l.VatRate)).ToList(),
            0m,
            string.Empty);

        var result = await _purchaseService.CreateAsync(draft, CancellationToken.None);
        if (!result.Succeeded)
        {
            StatusMessage = result.Message;
            return;
        }

        StatusMessage = Properties.Resources.PurchaseCompleted;
        foreach (var line in Lines)
        {
            line.PropertyChanged -= _lineChangedHandler;
        }

        Lines.Clear();
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        Subtotal = Lines.Sum(l => l.Quantity * l.UnitCost);
        var discount = Lines.Sum(l => l.Quantity * l.UnitCost * (l.DiscountRate / 100m));
        VatTotal = Lines.Sum(l => (l.Quantity * l.UnitCost - (l.Quantity * l.UnitCost * (l.DiscountRate / 100m))) * (l.VatRate / 100m));
        Total = Math.Round(Subtotal - discount + VatTotal, 2, MidpointRounding.AwayFromZero);
    }
}
