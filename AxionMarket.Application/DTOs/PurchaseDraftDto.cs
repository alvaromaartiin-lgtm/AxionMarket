namespace AxionMarket.Application.DTOs;

public record PurchaseDraftDto(
    Guid SupplierId,
    IReadOnlyCollection<PurchaseLineDto> Lines,
    decimal DocumentDiscount,
    string Notes);
