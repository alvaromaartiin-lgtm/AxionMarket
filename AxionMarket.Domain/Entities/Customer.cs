using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public PaymentMethod DefaultPaymentMethod { get; set; } = PaymentMethod.Cash;
    public decimal DiscountRate { get; set; }
    public int LoyaltyPoints { get; set; }
    public bool IsActive { get; set; } = true;
}
