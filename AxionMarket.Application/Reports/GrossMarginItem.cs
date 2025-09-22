namespace AxionMarket.Application.Reports;

public record GrossMarginItem(Guid ProductId, string ProductName, decimal Revenue, decimal Cost, decimal Margin);
