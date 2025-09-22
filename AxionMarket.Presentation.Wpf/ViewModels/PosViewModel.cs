using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Enums;
using AxionMarket.Presentation.Wpf.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class PosViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly ISalesService _salesService;
    private readonly ICashSessionService _cashSessionService;
    private readonly ILogger<PosViewModel> _logger;
    private readonly PropertyChangedEventHandler _lineChangedHandler;

    public ObservableCollection<PosLineViewModel> Lines { get; } = new();
    public ObservableCollection<ProductDto> SearchResults { get; } = new();

    [ObservableProperty]
    private string searchTerm = string.Empty;

    [ObservableProperty]
    private decimal subtotal;

    [ObservableProperty]
    private decimal discountTotal;

    [ObservableProperty]
    private decimal vatTotal;

    [ObservableProperty]
    private decimal total;

    [ObservableProperty]
    private decimal cashAmount;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand SearchCommand { get; }
    public IRelayCommand<ProductDto> AddProductCommand { get; }
    public IRelayCommand<PosLineViewModel> RemoveLineCommand { get; }
    public IRelayCommand ClearCommand { get; }
    public IAsyncRelayCommand ChargeCommand { get; }

    public PosViewModel(IProductService productService, ISalesService salesService, ICashSessionService cashSessionService, ILogger<PosViewModel> logger)
    {
        _productService = productService;
        _salesService = salesService;
        _cashSessionService = cashSessionService;
        _logger = logger;
        _lineChangedHandler = (_, _) => RecalculateTotals();

        SearchCommand = new AsyncRelayCommand(SearchAsync);
        AddProductCommand = new RelayCommand<ProductDto>(AddProduct);
        RemoveLineCommand = new RelayCommand<PosLineViewModel>(RemoveLine);
        ClearCommand = new RelayCommand(ClearSale);
        ChargeCommand = new AsyncRelayCommand(ChargeAsync);
    }

    private async Task SearchAsync()
    {
        SearchResults.Clear();
        var result = await _productService.SearchAsync(SearchTerm, CancellationToken.None);
        if (!result.Succeeded || result.Value is null)
        {
            StatusMessage = result.Message;
            return;
        }

        foreach (var product in result.Value)
        {
            SearchResults.Add(product);
        }
    }

    private void AddProduct(ProductDto? product)
    {
        if (product is null)
        {
            return;
        }

        var line = Lines.FirstOrDefault(l => l.ProductId == product.Id);
        if (line is null)
        {
            line = new PosLineViewModel(product.Id, product.Description, product.Price1, product.VatRate)
            {
                Quantity = 1,
                DiscountRate = 0
            };
            line.PropertyChanged += _lineChangedHandler;
            Lines.Add(line);
        }
        else
        {
            line.Quantity += 1;
        }

        RecalculateTotals();
        StatusMessage = string.Format(Properties.Resources.ProductAddedFormat, product.Description);
    }

    private void RemoveLine(PosLineViewModel? line)
    {
        if (line is null)
        {
            return;
        }

        line.PropertyChanged -= _lineChangedHandler;
        Lines.Remove(line);
        RecalculateTotals();
    }

    private void ClearSale()
    {
        foreach (var line in Lines)
        {
            line.PropertyChanged -= _lineChangedHandler;
        }

        Lines.Clear();
        CashAmount = 0;
        RecalculateTotals();
        StatusMessage = Properties.Resources.SaleCleared;
    }

    private void RecalculateTotals()
    {
        Subtotal = Lines.Sum(l => l.Quantity * l.UnitPrice);
        DiscountTotal = Lines.Sum(l => l.Quantity * l.UnitPrice * (l.DiscountRate / 100m));
        var taxable = Subtotal - DiscountTotal;
        VatTotal = Lines.Sum(l => (l.Quantity * l.UnitPrice - (l.Quantity * l.UnitPrice * (l.DiscountRate / 100m))) * (l.VatRate / 100m));
        Total = Math.Round(taxable + VatTotal, 2, MidpointRounding.AwayFromZero);
    }

    private async Task ChargeAsync()
    {
        if (Lines.Count == 0)
        {
            StatusMessage = Properties.Resources.SaleWithoutLines;
            return;
        }

        if (CashAmount < Total)
        {
            StatusMessage = Properties.Resources.PaymentInsufficient;
            return;
        }

        var sessionResult = await _cashSessionService.GetActiveSessionAsync(Guid.Empty, CancellationToken.None);
        Guid sessionId;
        if (!sessionResult.Succeeded || sessionResult.Value is null)
        {
            var openResult = await _cashSessionService.OpenSessionAsync(Guid.Empty, 0, CancellationToken.None);
            if (!openResult.Succeeded || openResult.Value is null)
            {
                StatusMessage = openResult.Message;
                return;
            }

            sessionId = openResult.Value.Id;
        }
        else
        {
            sessionId = sessionResult.Value.Id;
        }

        var lines = Lines.Select(l => new SaleLineDto(l.ProductId, l.Quantity, l.UnitPrice, l.DiscountRate, l.VatRate, l.Description)).ToList();
        var payments = new List<SalePaymentDto>
        {
            new SalePaymentDto(PaymentMethod.Cash, CashAmount)
        };

        var saleDraft = new SaleDraftDto(DocumentType.Ticket, null, sessionId, lines, payments, 0m, string.Empty);
        var saleResult = await _salesService.CreateSaleAsync(saleDraft, CancellationToken.None);
        if (!saleResult.Succeeded || saleResult.Value is null)
        {
            StatusMessage = saleResult.Message;
            return;
        }

        var change = CashAmount - saleResult.Value.Total;
        StatusMessage = string.Format(Properties.Resources.SaleCompletedFormat, change);
        ClearSale();
    }
}
