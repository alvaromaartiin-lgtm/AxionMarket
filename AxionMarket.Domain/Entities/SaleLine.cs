using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class SaleLine : BaseEntity
{
    public Guid SaleId { get; set; }
    public Sale? Sale { get; set; }
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal VatRate { get; set; }
    public decimal LineSubtotal { get; set; }
    public decimal LineDiscount { get; set; }
    public decimal LineVat { get; set; }
    public decimal LineTotal { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsReturn { get; set; }
}
