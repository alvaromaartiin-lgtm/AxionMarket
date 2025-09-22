using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AxionMarket.Presentation.Wpf.Models;

public partial class PurchaseLineEntry : ObservableObject
{
    public Guid ProductId { get; }

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private decimal quantity = 1m;

    [ObservableProperty]
    private decimal unitCost;

    [ObservableProperty]
    private decimal vatRate;

    [ObservableProperty]
    private decimal discountRate;

    [ObservableProperty]
    private decimal lineTotal;

    public PurchaseLineEntry(Guid productId, string description, decimal unitCost, decimal vatRate)
    {
        ProductId = productId;
        Description = description;
        UnitCost = unitCost;
        VatRate = vatRate;
        UpdateTotal();
    }

    partial void OnQuantityChanged(decimal value) => UpdateTotal();
    partial void OnUnitCostChanged(decimal value) => UpdateTotal();
    partial void OnDiscountRateChanged(decimal value) => UpdateTotal();
    partial void OnVatRateChanged(decimal value) => UpdateTotal();

    private void UpdateTotal()
    {
        var subtotal = Quantity * UnitCost;
        var discount = subtotal * (DiscountRate / 100m);
        var taxable = subtotal - discount;
        var vat = taxable * VatRate / 100m;
        LineTotal = Math.Round(taxable + vat, 2, MidpointRounding.AwayFromZero);
    }
}
