using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class MovimientoCajaConfiguration : IEntityTypeConfiguration<MovimientoCaja>
{
    public void Configure(EntityTypeBuilder<MovimientoCaja> builder)
    {
        builder.ToTable("MovimientosCaja");
        builder.Property(m => m.Importe).HasColumnType("decimal(18,2)");
        builder.HasOne(m => m.Empleado)
            .WithMany(e => e.MovimientosCaja)
            .HasForeignKey(m => m.EmpleadoId);
    }
}
