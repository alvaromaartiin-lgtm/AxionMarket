using AxionMarket.Domain.Enums;

namespace AxionMarket.Application.DTOs;

public record SaleLineDto(Guid ProductId, decimal Quantity, decimal UnitPrice, decimal DiscountRate, decimal VatRate, string Description, bool IsReturn = false);
