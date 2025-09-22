using System.Text;
using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.Extensions.Options;

namespace AxionMarket.Infrastructure.Printing;

public class EscPosTicketPrinter : ITicketPrinter
{
    private readonly DataPaths _paths;

    public EscPosTicketPrinter(IOptions<DataPaths> options)
    {
        _paths = options.Value;
    }

    public Task PrintSaleAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default)
    {
        var ticketDirectory = Path.Combine(_paths.DocumentsPath, "Tickets");
        Directory.CreateDirectory(ticketDirectory);
        var ticketPath = Path.Combine(ticketDirectory, $"{sale.DocumentNumber}_{DateTime.UtcNow:yyyyMMddHHmmss}.escpos");

        var builder = new StringBuilder();
        builder.AppendLine("\x1B@\x1B!0"); // init
        builder.AppendLine(companyProfile.Name);
        builder.AppendLine(companyProfile.TaxId);
        builder.AppendLine(companyProfile.Address);
        builder.AppendLine(new string('-', 32));
        foreach (var line in sale.Lines)
        {
            builder.AppendLine($"{line.Description}");
            builder.AppendLine($" {line.Quantity:0.##} x {line.UnitPrice:0.00} = {line.LineTotal:0.00}");
        }

        builder.AppendLine(new string('-', 32));
        builder.AppendLine($"Subtotal: {sale.Subtotal:0.00}");
        builder.AppendLine($"Descuento: {sale.DiscountTotal:0.00}");
        builder.AppendLine($"IVA: {sale.VatTotal:0.00}");
        builder.AppendLine($"TOTAL: {sale.Total:0.00}");
        builder.AppendLine("\x1DVA0"); // open drawer
        builder.AppendLine("\n\n\x1DV\x41\x00"); // cut

        File.WriteAllText(ticketPath, builder.ToString(), Encoding.UTF8);
        return Task.CompletedTask;
    }
}
