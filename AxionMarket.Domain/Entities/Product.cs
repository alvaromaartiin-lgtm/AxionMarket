using System.Collections.Generic;

namespace AxionMarket.Domain.Entities;

public class Product : BaseEntity
{
    public string Sku { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Unit { get; set; } = "UND";
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
    public decimal CostPrice { get; set; }
    public decimal Price1 { get; set; }
    public decimal Price2 { get; set; }
    public decimal Price3 { get; set; }
    public decimal VatRate { get; set; }
    public bool IsVatExempt { get; set; }
    public bool TrackInventory { get; set; } = true;
    public decimal MinimumStock { get; set; }
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}
