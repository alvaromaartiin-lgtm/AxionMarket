using System;
using System.Threading;
using AxionMarket.Application.Services;
using AxionMarket.Domain.Enums;
using AxionMarket.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Tests;

public class DocumentNumberServiceTests
{
    [Fact]
    public async Task SequentialNumbersAreGenerated()
    {
        var options = new DbContextOptionsBuilder<AxionMarketDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new AxionMarketDbContext(options);
        context.Database.EnsureCreated();

        var service = new DocumentNumberService(context);
        var first = await service.GetNextNumberAsync(DocumentType.Ticket, CancellationToken.None);
        var second = await service.GetNextNumberAsync(DocumentType.Ticket, CancellationToken.None);

        Assert.Equal("TKT000001", first.Value);
        Assert.Equal("TKT000002", second.Value);
    }
}
