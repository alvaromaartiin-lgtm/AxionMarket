using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Reports;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly IReportService _reportService;

    public ObservableCollection<SalesSummaryItem> SalesByDate { get; } = new();
    public ObservableCollection<SalesSummaryItem> SalesByProduct { get; } = new();
    public ObservableCollection<SalesSummaryItem> SalesByCustomer { get; } = new();
    public ObservableCollection<SalesSummaryItem> SalesByPayment { get; } = new();
    public ObservableCollection<VatSummaryItem> VatSummary { get; } = new();
    public ObservableCollection<StockReportItem> LowStock { get; } = new();
    public ObservableCollection<GrossMarginItem> GrossMargins { get; } = new();

    [ObservableProperty]
    private DateTime fromDate = DateTime.Today.AddDays(-7);

    [ObservableProperty]
    private DateTime toDate = DateTime.Today;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand LoadReportsCommand { get; }

    public ReportsViewModel(IReportService reportService)
    {
        _reportService = reportService;
        LoadReportsCommand = new AsyncRelayCommand(LoadReportsAsync);
    }

    private async Task LoadReportsAsync()
    {
        SalesByDate.Clear();
        SalesByProduct.Clear();
        SalesByCustomer.Clear();
        SalesByPayment.Clear();
        VatSummary.Clear();
        LowStock.Clear();
        GrossMargins.Clear();

        var from = FromDate.Date;
        var to = ToDate.Date.AddDays(1).AddSeconds(-1);

        var salesByDate = await _reportService.GetSalesByDateAsync(from, to, CancellationToken.None);
        foreach (var item in salesByDate)
        {
            SalesByDate.Add(item);
        }

        var salesByProduct = await _reportService.GetSalesByProductAsync(from, to, CancellationToken.None);
        foreach (var item in salesByProduct)
        {
            SalesByProduct.Add(item);
        }

        var salesByCustomer = await _reportService.GetSalesByCustomerAsync(from, to, CancellationToken.None);
        foreach (var item in salesByCustomer)
        {
            SalesByCustomer.Add(item);
        }

        var salesByPayment = await _reportService.GetSalesByPaymentMethodAsync(from, to, CancellationToken.None);
        foreach (var item in salesByPayment)
        {
            SalesByPayment.Add(item);
        }

        var vatSummary = await _reportService.GetVatSummaryAsync(from, to, CancellationToken.None);
        foreach (var item in vatSummary)
        {
            VatSummary.Add(item);
        }

        var lowStock = await _reportService.GetLowStockAsync(CancellationToken.None);
        foreach (var item in lowStock)
        {
            LowStock.Add(item);
        }

        var grossMargins = await _reportService.GetGrossMarginAsync(from, to, CancellationToken.None);
        foreach (var item in grossMargins)
        {
            GrossMargins.Add(item);
        }

        StatusMessage = Properties.Resources.ReportsLoaded;
    }
}
