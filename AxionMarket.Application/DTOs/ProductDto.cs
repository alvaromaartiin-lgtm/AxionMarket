namespace AxionMarket.Application.DTOs;

public record ProductDto(
    Guid Id,
    string Sku,
    string Barcode,
    string Description,
    decimal Price1,
    decimal Price2,
    decimal Price3,
    decimal VatRate,
    bool IsVatExempt,
    decimal StockTotal);
