using AxionMarket.Domain.Enums;

namespace AxionMarket.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string Name,
    string TaxId,
    string Email,
    string Phone,
    decimal CreditLimit,
    PaymentMethod DefaultPaymentMethod,
    decimal DiscountRate,
    int LoyaltyPoints);
