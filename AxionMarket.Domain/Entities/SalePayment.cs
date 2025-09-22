using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class SalePayment : BaseEntity
{
    public Guid SaleId { get; set; }
    public Sale? Sale { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
}
