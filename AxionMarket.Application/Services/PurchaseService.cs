using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IAxionMarketDbContext _context;
    private readonly IDocumentNumberService _documentNumberService;
    private readonly IAuditService _auditService;

    public PurchaseService(IAxionMarketDbContext context, IDocumentNumberService documentNumberService, IAuditService auditService)
    {
        _context = context;
        _documentNumberService = documentNumberService;
        _auditService = auditService;
    }

    public async Task<Result<Purchase>> CreateAsync(PurchaseDraftDto draft, CancellationToken cancellationToken = default)
    {
        if (draft.Lines.Count == 0)
        {
            return Result<Purchase>.Failure("La compra no contiene líneas");
        }

        var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == draft.SupplierId, cancellationToken);
        if (supplier is null)
        {
            return Result<Purchase>.Failure("Proveedor no encontrado");
        }

        var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.IsDefault, cancellationToken) ??
                         await _context.Warehouses.FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if (warehouse is null)
        {
            return Result<Purchase>.Failure("Debe configurar al menos un almacén");
        }

        var documentNumber = await _documentNumberService.GetNextNumberAsync(DocumentType.Purchase, cancellationToken);
        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            SupplierId = supplier.Id,
            DocumentNumber = documentNumber,
            Notes = draft.Notes
        };

        var productIds = draft.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(cancellationToken);
        if (products.Count != productIds.Count)
        {
            return Result<Purchase>.Failure("Alguno de los productos no existe");
        }

        decimal subtotal = 0m;
        decimal discountTotal = 0m;
        decimal vatTotal = 0m;

        foreach (var line in draft.Lines)
        {
            var product = products.First(p => p.Id == line.ProductId);
            var lineSubtotal = decimal.Round(line.Quantity * line.UnitCost, 2, MidpointRounding.AwayFromZero);
            var lineDiscount = decimal.Round(lineSubtotal * (line.DiscountRate / 100m), 2, MidpointRounding.AwayFromZero);
            var taxableBase = lineSubtotal - lineDiscount;
            var vatRate = line.VatRate;
            var lineVat = decimal.Round(taxableBase * vatRate / 100m, 2, MidpointRounding.AwayFromZero);
            var lineTotal = taxableBase + lineVat;

            var purchaseLine = new PurchaseLine
            {
                Id = Guid.NewGuid(),
                PurchaseId = purchase.Id,
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost,
                DiscountRate = line.DiscountRate,
                VatRate = vatRate,
                LineSubtotal = lineSubtotal,
                LineDiscount = lineDiscount,
                LineVat = lineVat,
                LineTotal = lineTotal
            };

            purchase.Lines.Add(purchaseLine);
            subtotal += lineSubtotal;
            discountTotal += lineDiscount;
            vatTotal += lineVat;

            await ApplyStockMovementAsync(product.Id, warehouse.Id, line.Quantity, StockMovementType.Purchase, purchase.DocumentNumber, cancellationToken);
            await UpdateCostPriceAsync(product, line.UnitCost, line.Quantity, cancellationToken);
        }

        purchase.Subtotal = decimal.Round(subtotal, 2, MidpointRounding.AwayFromZero);
        purchase.DiscountTotal = decimal.Round(discountTotal + draft.DocumentDiscount, 2, MidpointRounding.AwayFromZero);
        purchase.VatTotal = decimal.Round(vatTotal, 2, MidpointRounding.AwayFromZero);
        purchase.Total = decimal.Round(purchase.Subtotal - purchase.DiscountTotal + purchase.VatTotal, 2, MidpointRounding.AwayFromZero);

        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(Guid.Empty, "PURCHASE_CREATE", nameof(Purchase), purchase.Id.ToString(), $"Total: {purchase.Total:0.00}", cancellationToken);
        return Result<Purchase>.Success(purchase, "Compra registrada");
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
            Description = $"Movimiento generado por compra {reference}"
        });
    }

    private async Task UpdateCostPriceAsync(Product product, decimal unitCost, decimal quantity, CancellationToken cancellationToken)
    {
        var stockQuantity = await _context.Stocks.Where(s => s.ProductId == product.Id).SumAsync(s => s.Quantity, cancellationToken);
        if (stockQuantity <= 0)
        {
            product.CostPrice = unitCost;
            return;
        }

        var currentCost = product.CostPrice;
        var newCost = ((currentCost * stockQuantity) + (unitCost * quantity)) / (stockQuantity + quantity);
        product.CostPrice = decimal.Round(newCost, 4, MidpointRounding.AwayFromZero);
    }
}
