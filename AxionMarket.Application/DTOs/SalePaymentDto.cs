using AxionMarket.Domain.Enums;

namespace AxionMarket.Application.DTOs;

public record SalePaymentDto(PaymentMethod Method, decimal Amount);
