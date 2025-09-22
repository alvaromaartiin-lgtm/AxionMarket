namespace AxionMarket.Application.Reports;

public record SalesSummaryItem(DateTime Date, string Group, decimal NetTotal, decimal VatTotal, decimal GrandTotal);
