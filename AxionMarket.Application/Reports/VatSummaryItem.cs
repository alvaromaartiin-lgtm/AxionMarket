namespace AxionMarket.Application.Reports;

public record VatSummaryItem(decimal VatRate, decimal TaxBase, decimal VatAmount);
