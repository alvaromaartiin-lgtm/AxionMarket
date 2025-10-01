using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class MovimientoAlmacenConfiguration : IEntityTypeConfiguration<MovimientoAlmacen>
{
    public void Configure(EntityTypeBuilder<MovimientoAlmacen> builder)
    {
        builder.ToTable("MovimientosAlmacen");
        builder.Property(m => m.Cantidad).HasColumnType("decimal(18,2)");
        builder.HasOne(m => m.Articulo)
            .WithMany(a => a.Movimientos)
            .HasForeignKey(m => m.ArticuloId);

        builder.HasOne(m => m.Empleado)
            .WithMany()
            .HasForeignKey(m => m.EmpleadoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(m => m.Proveedor)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(m => m.ProveedorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
