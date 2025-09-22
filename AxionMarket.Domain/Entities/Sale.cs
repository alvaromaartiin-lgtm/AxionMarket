using System.Collections.Generic;
using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class Sale : BaseEntity
{
    public string DocumentNumber { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; } = DocumentType.Ticket;
    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public Guid CashSessionId { get; set; }
    public CashSession? CashSession { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal VatTotal { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }
    public bool IsVoided { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<SaleLine> Lines { get; set; } = new List<SaleLine>();
    public ICollection<SalePayment> Payments { get; set; } = new List<SalePayment>();
}
