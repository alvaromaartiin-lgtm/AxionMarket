using System.Collections.Generic;

namespace AxionMarket.Domain.Entities;

public class Purchase : BaseEntity
{
    public string DocumentNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal VatTotal { get; set; }
    public decimal Total { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<PurchaseLine> Lines { get; set; } = new List<PurchaseLine>();
}
