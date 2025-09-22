using System;
using System.Threading;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Services;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using AxionMarket.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AxionMarket.Tests;

public class SalesServiceTests
{
    private AxionMarketDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AxionMarketDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AxionMarketDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    private static ITicketPrinter TicketPrinter => new TicketPrinterStub();
    private static IInvoiceExporter InvoiceExporter => new InvoiceExporterStub();

    [Fact]
    public async Task CreateSale_ComputesTotalsCorrectly()
    {
        using var context = CreateContext();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Sku = "PRD01",
            Description = "Producto de prueba",
            Price1 = 10m,
            VatRate = 21m,
            CostPrice = 5m
        };
        context.Products.Add(product);
        context.Warehouses.Add(new Warehouse { Id = Guid.NewGuid(), Name = "Principal", Code = "PRINC", IsDefault = true });
        var session = new CashSession { Id = Guid.NewGuid(), OpenedByUserId = Guid.Empty, OpeningAmount = 0m, IsOpen = true };
        context.CashSessions.Add(session);
        await context.SaveChangesAsync();

        var documentNumberService = new DocumentNumberService(context);
        IAuditService auditService = new AuditService(context);
        var service = new SalesService(context, documentNumberService, auditService, TicketPrinter, InvoiceExporter, NullLogger<SalesService>.Instance);

        var draft = new SaleDraftDto(DocumentType.Ticket, null, session.Id,
            new[] { new SaleLineDto(product.Id, 2, 10m, 0, product.VatRate, product.Description) },
            new[] { new SalePaymentDto(PaymentMethod.Cash, 25m) },
            0m,
            string.Empty);

        var result = await service.CreateSaleAsync(draft);

        Assert.True(result.Succeeded);
        var sale = Assert.IsType<Sale>(result.Value);
        Assert.Equal(20m, sale.Subtotal);
        Assert.Equal(0m, sale.DiscountTotal);
        Assert.Equal(4.2m, sale.VatTotal);
        Assert.Equal(24.2m, sale.Total);
        Assert.Equal(0.8m, sale.ChangeAmount);
    }

    [Fact]
    public async Task CreateSale_UpdatesStock()
    {
        using var context = CreateContext();
        var warehouse = new Warehouse { Id = Guid.NewGuid(), Name = "Principal", Code = "PRINC", IsDefault = true };
        context.Warehouses.Add(warehouse);
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Sku = "STK01",
            Description = "Con stock",
            Price1 = 5m,
            VatRate = 21m,
            CostPrice = 2m
        };
        context.Products.Add(product);
        context.Stocks.Add(new Stock { ProductId = product.Id, WarehouseId = warehouse.Id, Quantity = 10m });
        var session = new CashSession { Id = Guid.NewGuid(), OpenedByUserId = Guid.Empty, OpeningAmount = 0m, IsOpen = true };
        context.CashSessions.Add(session);
        await context.SaveChangesAsync();

        var service = new SalesService(context, new DocumentNumberService(context), new AuditService(context), TicketPrinter, InvoiceExporter, NullLogger<SalesService>.Instance);
        var draft = new SaleDraftDto(DocumentType.Ticket, null, session.Id,
            new[] { new SaleLineDto(product.Id, 3, 5m, 0, product.VatRate, product.Description) },
            new[] { new SalePaymentDto(PaymentMethod.Cash, 20m) },
            0m,
            string.Empty);

        var result = await service.CreateSaleAsync(draft);
        Assert.True(result.Succeeded);
        var stock = await context.Stocks.FirstAsync();
        Assert.Equal(7m, stock.Quantity);
    }

    private sealed class TicketPrinterStub : ITicketPrinter
    {
        public Task PrintSaleAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class InvoiceExporterStub : IInvoiceExporter
    {
        public Task<byte[]> GenerateInvoicePdfAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    }
}
