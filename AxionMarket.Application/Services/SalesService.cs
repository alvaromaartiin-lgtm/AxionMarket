using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AxionMarket.Application.Services;

public class SalesService : ISalesService
{
    private readonly IAxionMarketDbContext _context;
    private readonly IDocumentNumberService _documentNumberService;
    private readonly IAuditService _auditService;
    private readonly ITicketPrinter _ticketPrinter;
    private readonly IInvoiceExporter _invoiceExporter;
    private readonly ILogger<SalesService> _logger;

    public SalesService(
        IAxionMarketDbContext context,
        IDocumentNumberService documentNumberService,
        IAuditService auditService,
        ITicketPrinter ticketPrinter,
        IInvoiceExporter invoiceExporter,
        ILogger<SalesService> logger)
    {
        _context = context;
        _documentNumberService = documentNumberService;
        _auditService = auditService;
        _ticketPrinter = ticketPrinter;
        _invoiceExporter = invoiceExporter;
        _logger = logger;
    }

    public async Task<Result<Sale>> CreateSaleAsync(SaleDraftDto saleDraft, CancellationToken cancellationToken = default)
    {
        if (saleDraft.Lines.Count == 0)
        {
            return Result<Sale>.Failure("La venta no contiene líneas");
        }

        var cashSession = await _context.CashSessions.FirstOrDefaultAsync(cs => cs.Id == saleDraft.CashSessionId && cs.IsOpen, cancellationToken);
        if (cashSession is null)
        {
            return Result<Sale>.Failure("No existe una caja abierta seleccionada");
        }

        var productIds = saleDraft.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(cancellationToken);
        if (products.Count != productIds.Count)
        {
            return Result<Sale>.Failure("Alguno de los productos no existe");
        }

        var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.IsDefault, cancellationToken) ??
                         await _context.Warehouses.FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if (warehouse is null)
        {
            return Result<Sale>.Failure("Debe configurar al menos un almacén");
        }

        var documentNumber = await _documentNumberService.GetNextNumberAsync(saleDraft.DocumentType, cancellationToken);
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            DocumentNumber = documentNumber,
            DocumentType = saleDraft.DocumentType,
            CustomerId = saleDraft.CustomerId,
            CashSessionId = saleDraft.CashSessionId,
            Notes = saleDraft.Notes
        };

        decimal subtotal = 0m;
        decimal discountTotal = 0m;
        decimal vatTotal = 0m;

        foreach (var line in saleDraft.Lines)
        {
            var product = products.First(p => p.Id == line.ProductId);
            var quantity = line.IsReturn ? -Math.Abs(line.Quantity) : Math.Abs(line.Quantity);
            var lineSubtotal = decimal.Round(quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero);
            var discountRate = line.DiscountRate;
            var lineDiscount = decimal.Round(lineSubtotal * (discountRate / 100m), 2, MidpointRounding.AwayFromZero);
            var taxableBase = lineSubtotal - lineDiscount;
            var vatRate = product.IsVatExempt ? 0m : (line.VatRate > 0 ? line.VatRate : product.VatRate);
            var lineVat = decimal.Round(taxableBase * vatRate / 100m, 2, MidpointRounding.AwayFromZero);
            var lineTotal = taxableBase + lineVat;

            var saleLine = new SaleLine
            {
                Id = Guid.NewGuid(),
                SaleId = sale.Id,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = line.UnitPrice,
                DiscountRate = discountRate,
                VatRate = vatRate,
                LineSubtotal = lineSubtotal,
                LineDiscount = lineDiscount,
                LineVat = lineVat,
                LineTotal = lineTotal,
                Description = string.IsNullOrWhiteSpace(line.Description) ? product.Description : line.Description,
                IsReturn = line.IsReturn
            };

            sale.Lines.Add(saleLine);
            subtotal += lineSubtotal;
            discountTotal += lineDiscount;
            vatTotal += lineVat;

            if (product.TrackInventory)
            {
                await ApplyStockMovementAsync(product.Id, warehouse.Id, -quantity, line.IsReturn ? StockMovementType.Return : StockMovementType.Sale, sale.DocumentNumber, cancellationToken);
            }
        }

        sale.Subtotal = decimal.Round(subtotal, 2, MidpointRounding.AwayFromZero);
        sale.DiscountTotal = decimal.Round(discountTotal + saleDraft.DocumentDiscount, 2, MidpointRounding.AwayFromZero);
        sale.VatTotal = decimal.Round(vatTotal, 2, MidpointRounding.AwayFromZero);
        var total = sale.Subtotal - sale.DiscountTotal + sale.VatTotal;
        sale.Total = decimal.Round(total, 2, MidpointRounding.AwayFromZero);

        var paymentsTotal = saleDraft.Payments.Sum(p => p.Amount);
        sale.PaidAmount = paymentsTotal;
        sale.ChangeAmount = decimal.Round(paymentsTotal - sale.Total, 2, MidpointRounding.AwayFromZero);

        if (sale.DocumentType != DocumentType.Return && paymentsTotal < sale.Total)
        {
            return Result<Sale>.Failure("Los pagos no cubren el total");
        }

        foreach (var payment in saleDraft.Payments)
        {
            sale.Payments.Add(new SalePayment
            {
                Id = Guid.NewGuid(),
                SaleId = sale.Id,
                Method = payment.Method,
                Amount = payment.Amount
            });

            if (payment.Method == PaymentMethod.Cash && payment.Amount != 0)
            {
                var movementType = payment.Amount >= 0 ? CashMovementType.Sale : CashMovementType.Refund;
                await RegisterCashMovementAsync(cashSession.Id, payment.Amount, sale.DocumentNumber, movementType, cancellationToken);
            }
        }

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync(cancellationToken);

        await _auditService.RecordAsync(Guid.Empty, "SALE_CREATE", nameof(Sale), sale.Id.ToString(), $"Total: {sale.Total:0.00}", cancellationToken);

        try
        {
            var company = await _context.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
            if (company != null)
            {
                await _ticketPrinter.PrintSaleAsync(sale, company, cancellationToken);
                if (sale.DocumentType == DocumentType.Invoice)
                {
                    _ = await _invoiceExporter.GenerateInvoicePdfAsync(sale, company, cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error al imprimir o generar documento de la venta {SaleId}", sale.Id);
        }

        return Result<Sale>.Success(sale, "Venta registrada correctamente");
    }

    public async Task<Result<Sale>> VoidSaleAsync(Guid saleId, Guid userId, string reason, CancellationToken cancellationToken = default)
    {
        var sale = await _context.Sales
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken);
        if (sale is null)
        {
            return Result<Sale>.Failure("Venta no encontrada");
        }

        if (sale.IsVoided)
        {
            return Result<Sale>.Failure("La venta ya está anulada");
        }

        sale.IsVoided = true;
        sale.Notes += $"\nANULADO: {reason}";

        var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.IsDefault, cancellationToken) ??
                         await _context.Warehouses.FirstOrDefaultAsync(cancellationToken: cancellationToken);

        foreach (var line in sale.Lines)
        {
            if (!line.IsReturn)
            {
                await ApplyStockMovementAsync(line.ProductId, warehouse!.Id, Math.Abs(line.Quantity), StockMovementType.Adjustment, sale.DocumentNumber + "-VOID", cancellationToken);
            }
        }

        foreach (var payment in sale.Payments.Where(p => p.Method == PaymentMethod.Cash))
        {
            await RegisterCashMovementAsync(sale.CashSessionId, -payment.Amount, $"{sale.DocumentNumber}-ANUL", CashMovementType.Refund, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(userId, "SALE_VOID", nameof(Sale), sale.Id.ToString(), reason, cancellationToken);
        return Result<Sale>.Success(sale, "Venta anulada");
    }

    public async Task<Result<Sale>> GetSaleAsync(Guid saleId, CancellationToken cancellationToken = default)
    {
        var sale = await _context.Sales
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken);
        return sale is null
            ? Result<Sale>.Failure("Venta no encontrada")
            : Result<Sale>.Success(sale);
    }

    private async Task ApplyStockMovementAsync(Guid productId, Guid warehouseId, decimal quantity, StockMovementType movementType, string reference, CancellationToken cancellationToken)
    {
        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == productId && s.WarehouseId == warehouseId, cancellationToken);
        if (stock is null)
        {
            stock = new Stock
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = 0
            };
            _context.Stocks.Add(stock);
        }

        stock.Quantity += quantity;

        _context.StockMovements.Add(new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            WarehouseId = warehouseId,
            Quantity = quantity,
            MovementType = movementType,
            Reference = reference,
            Description = $"Movimiento generado por venta {reference}"
        });
    }

    private Task RegisterCashMovementAsync(Guid cashSessionId, decimal amount, string description, CashMovementType type, CancellationToken cancellationToken)
    {
        var cashMovement = new CashMovement
        {
            Id = Guid.NewGuid(),
            CashSessionId = cashSessionId,
            Amount = amount,
            Description = description,
            MovementType = type,
            OccurredAt = DateTime.UtcNow
        };

        _context.CashMovements.Add(cashMovement);
        return Task.CompletedTask;
    }
}
