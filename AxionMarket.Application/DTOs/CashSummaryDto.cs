namespace AxionMarket.Application.DTOs;

public record CashSummaryDto(
    Guid SessionId,
    DateTime OpenedAt,
    DateTime? ClosedAt,
    decimal OpeningAmount,
    decimal ClosingAmount,
    decimal SalesTotal,
    decimal CashIn,
    decimal CashOut,
    decimal Difference);
