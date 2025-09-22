namespace AxionMarket.Application.DTOs;

public record PurchaseLineDto(Guid ProductId, decimal Quantity, decimal UnitCost, decimal DiscountRate, decimal VatRate);
