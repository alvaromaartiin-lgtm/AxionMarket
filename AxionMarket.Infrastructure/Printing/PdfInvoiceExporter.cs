using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.Extensions.Options;

namespace AxionMarket.Infrastructure.Printing;

public class PdfInvoiceExporter : IInvoiceExporter
{
    private readonly DataPaths _paths;

    public PdfInvoiceExporter(IOptions<DataPaths> options)
    {
        _paths = options.Value;
    }

    public Task<byte[]> GenerateInvoicePdfAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default)
    {
        var pdfDirectory = Path.Combine(_paths.DocumentsPath, "Facturas");
        Directory.CreateDirectory(pdfDirectory);
        var filePath = Path.Combine(pdfDirectory, $"{sale.DocumentNumber}.pdf");

        var lines = new List<string>
        {
            $"{companyProfile.Name} - {companyProfile.TaxId}",
            companyProfile.Address,
            $"Factura {sale.DocumentNumber}",
            $"Fecha {sale.CreatedAt:dd/MM/yyyy HH:mm}",
            $"Cliente {(sale.Customer?.Name ?? "Contado")}",
            string.Empty
        };

        lines.AddRange(sale.Lines.Select(l => $"{l.Quantity:0.##} x {l.UnitPrice:0.00} = {l.LineTotal:0.00}").ToList());
        lines.Add("--------------------------------");
        lines.Add($"Subtotal: {sale.Subtotal:0.00}");
        lines.Add($"Descuento: {sale.DiscountTotal:0.00}");
        lines.Add($"IVA: {sale.VatTotal:0.00}");
        lines.Add($"Total: {sale.Total:0.00}");

        var pdfContent = BuildSimplePdf(lines);
        File.WriteAllBytes(filePath, pdfContent);
        return Task.FromResult(pdfContent);
    }

    private static byte[] BuildSimplePdf(IEnumerable<string> lines)
    {
        using var ms = new MemoryStream();
        using var writer = new StreamWriter(ms, Encoding.ASCII, leaveOpen: true);
        writer.WriteLine("%PDF-1.4");
        writer.Flush();

        var offsets = new List<long>();

        offsets.Add(ms.Position);
        writer.WriteLine("1 0 obj<< /Type /Catalog /Pages 2 0 R >>endobj");
        writer.Flush();

        offsets.Add(ms.Position);
        writer.WriteLine("2 0 obj<< /Type /Pages /Count 1 /Kids [3 0 R] >>endobj");
        writer.Flush();

        offsets.Add(ms.Position);
        writer.WriteLine("3 0 obj<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>endobj");
        writer.Flush();

        var content = BuildContentStream(lines);
        offsets.Add(ms.Position);
        writer.WriteLine($"4 0 obj<< /Length {content.Length} >>stream");
        writer.Flush();
        var contentBytes = Encoding.ASCII.GetBytes(content);
        ms.Write(contentBytes, 0, contentBytes.Length);
        writer.WriteLine("endstream");
        writer.WriteLine("endobj");
        writer.Flush();

        offsets.Add(ms.Position);
        writer.WriteLine("5 0 obj<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>endobj");
        writer.Flush();

        var xrefPosition = ms.Position;
        writer.WriteLine("xref");
        writer.WriteLine("0 6");
        writer.WriteLine("0000000000 65535 f ");
        foreach (var offset in offsets)
        {
            writer.WriteLine(offset.ToString("0000000000") + " 00000 n ");
        }

        writer.WriteLine("trailer<< /Size 6 /Root 1 0 R >>");
        writer.WriteLine("startxref");
        writer.WriteLine(xrefPosition.ToString());
        writer.WriteLine("%%EOF");
        writer.Flush();
        return ms.ToArray();
    }

    private static string BuildContentStream(IEnumerable<string> lines)
    {
        var builder = new StringBuilder();
        builder.AppendLine("BT");
        builder.AppendLine("/F1 12 Tf");
        var y = 800;
        foreach (var line in lines)
        {
            builder.AppendLine($"50 {y} Td ({EscapePdfText(line)}) Tj");
            builder.AppendLine("0 -16 Td");
            y -= 16;
        }

        builder.AppendLine("ET");
        return builder.ToString();
    }

    private static string EscapePdfText(string text)
    {
        return text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
