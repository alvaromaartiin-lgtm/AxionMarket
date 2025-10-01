using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class LineaVentaConfiguration : IEntityTypeConfiguration<LineaVenta>
{
    public void Configure(EntityTypeBuilder<LineaVenta> builder)
    {
        builder.ToTable("LineasVenta");
        builder.Property(l => l.Cantidad).HasColumnType("decimal(18,2)");
        builder.Property(l => l.PrecioUnitario).HasColumnType("decimal(18,2)");
        builder.Property(l => l.Descuento).HasColumnType("decimal(18,2)");
        builder.Property(l => l.Impuesto).HasColumnType("decimal(18,2)");
        builder.Property(l => l.TotalLinea).HasColumnType("decimal(18,2)");

        builder.HasOne(l => l.Articulo)
            .WithMany(a => a.Lineas)
            .HasForeignKey(l => l.ArticuloId);
    }
}
