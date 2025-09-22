namespace AxionMarket.Application.Reports;

public record StockReportItem(Guid ProductId, string ProductName, decimal Quantity, decimal MinimumStock);
