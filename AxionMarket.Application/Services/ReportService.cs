using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Reports;
using AxionMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class ReportService : IReportService
{
    private readonly IAxionMarketDbContext _context;

    public ReportService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByDateAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Where(s => s.CreatedAt >= from && s.CreatedAt <= to && !s.IsVoided)
            .GroupBy(s => s.CreatedAt.Date)
            .Select(g => new SalesSummaryItem(g.Key, g.Key.ToString("yyyy-MM-dd"), g.Sum(s => s.Subtotal - s.DiscountTotal), g.Sum(s => s.VatTotal), g.Sum(s => s.Total)))
            .OrderBy(i => i.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByProductAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.SaleLines
            .Where(sl => sl.Sale!.CreatedAt >= from && sl.Sale.CreatedAt <= to && !sl.Sale.IsVoided)
            .GroupBy(sl => new { sl.ProductId, sl.Product!.Description })
            .Select(g => new SalesSummaryItem(from.Date, g.Key.Description, g.Sum(sl => sl.LineSubtotal - sl.LineDiscount), g.Sum(sl => sl.LineVat), g.Sum(sl => sl.LineTotal)))
            .OrderByDescending(i => i.GrandTotal)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByCustomerAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Where(s => s.CreatedAt >= from && s.CreatedAt <= to && !s.IsVoided)
            .GroupBy(s => s.Customer!.Name)
            .Select(g => new SalesSummaryItem(from.Date, g.Key ?? "Contado", g.Sum(s => s.Subtotal - s.DiscountTotal), g.Sum(s => s.VatTotal), g.Sum(s => s.Total)))
            .OrderByDescending(i => i.GrandTotal)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalesSummaryItem>> GetSalesByPaymentMethodAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.SalePayments
            .Where(sp => sp.Sale!.CreatedAt >= from && sp.Sale.CreatedAt <= to && !sp.Sale.IsVoided)
            .GroupBy(sp => sp.Method)
            .Select(g => new SalesSummaryItem(from.Date, g.Key.ToString(), g.Sum(sp => sp.Amount), 0m, g.Sum(sp => sp.Amount)))
            .OrderByDescending(i => i.GrandTotal)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<VatSummaryItem>> GetVatSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.SaleLines
            .Where(sl => sl.Sale!.CreatedAt >= from && sl.Sale.CreatedAt <= to && !sl.Sale.IsVoided)
            .GroupBy(sl => sl.VatRate)
            .Select(g => new VatSummaryItem(g.Key, g.Sum(sl => sl.LineSubtotal - sl.LineDiscount), g.Sum(sl => sl.LineVat)))
            .OrderBy(item => item.VatRate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<StockReportItem>> GetCurrentStockAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .GroupBy(s => new { s.ProductId, s.Product!.Description, s.Product.MinimumStock })
            .Select(g => new StockReportItem(g.Key.ProductId, g.Key.Description, g.Sum(s => s.Quantity), g.Key.MinimumStock))
            .OrderBy(i => i.ProductName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<StockReportItem>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Stocks
            .GroupBy(s => new { s.ProductId, s.Product!.Description, s.Product.MinimumStock })
            .Select(g => new StockReportItem(g.Key.ProductId, g.Key.Description, g.Sum(s => s.Quantity), g.Key.MinimumStock))
            .Where(item => item.Quantity <= item.MinimumStock)
            .OrderBy(item => item.Quantity)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<GrossMarginItem>> GetGrossMarginAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.SaleLines
            .Where(sl => sl.Sale!.CreatedAt >= from && sl.Sale.CreatedAt <= to && !sl.Sale.IsVoided)
            .GroupBy(sl => new { sl.ProductId, sl.Product!.Description, sl.Product.CostPrice })
            .Select(g => new GrossMarginItem(
                g.Key.ProductId,
                g.Key.Description,
                g.Sum(sl => sl.LineTotal),
                g.Sum(sl => sl.Quantity * g.Key.CostPrice),
                g.Sum(sl => sl.LineTotal) - g.Sum(sl => sl.Quantity * g.Key.CostPrice)))
            .OrderByDescending(item => item.Margin)
            .ToListAsync(cancellationToken);
    }
}
