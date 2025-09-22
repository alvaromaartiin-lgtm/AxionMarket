using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AxionMarket.Presentation.Wpf.Models;

public partial class PosLineViewModel : ObservableObject
{
    public Guid ProductId { get; }

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private decimal quantity = 1m;

    [ObservableProperty]
    private decimal unitPrice;

    [ObservableProperty]
    private decimal discountRate;

    [ObservableProperty]
    private decimal vatRate;

    [ObservableProperty]
    private decimal lineTotal;

    public PosLineViewModel(Guid productId, string description, decimal unitPrice, decimal vatRate)
    {
        ProductId = productId;
        Description = description;
        UnitPrice = unitPrice;
        VatRate = vatRate;
        UpdateTotal();
    }

    partial void OnQuantityChanged(decimal value) => UpdateTotal();
    partial void OnUnitPriceChanged(decimal value) => UpdateTotal();
    partial void OnDiscountRateChanged(decimal value) => UpdateTotal();

    private void UpdateTotal()
    {
        var subtotal = Quantity * UnitPrice;
        var discount = subtotal * (DiscountRate / 100m);
        var taxable = subtotal - discount;
        var vat = taxable * VatRate / 100m;
        LineTotal = Math.Round(taxable + vat, 2, MidpointRounding.AwayFromZero);
    }
}
