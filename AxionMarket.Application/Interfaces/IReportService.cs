using AxionMarket.Application.Reports;

namespace AxionMarket.Application.Interfaces;

public interface IReportService
{
    Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByDateAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByProductAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByCustomerAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByPaymentMethodAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<VatSummaryItem>> GetVatSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<StockReportItem>> GetCurrentStockAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<StockReportItem>> GetLowStockAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<GrossMarginItem>> GetGrossMarginAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
