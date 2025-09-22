using AxionMarket.Domain.Enums;

namespace AxionMarket.Application.DTOs;

public record SaleDraftDto(
    DocumentType DocumentType,
    Guid? CustomerId,
    Guid CashSessionId,
    IReadOnlyCollection<SaleLineDto> Lines,
    IReadOnlyCollection<SalePaymentDto> Payments,
    decimal DocumentDiscount,
    string Notes);
