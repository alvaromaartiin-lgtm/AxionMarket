using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class ConteoCajaConfiguration : IEntityTypeConfiguration<ConteoCaja>
{
    public void Configure(EntityTypeBuilder<ConteoCaja> builder)
    {
        builder.ToTable("ConteosCaja");
        builder.Property(c => c.EfectivoInicial).HasColumnType("decimal(18,2)");
        builder.Property(c => c.EfectivoFinal).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Diferencia).HasColumnType("decimal(18,2)");
        builder.HasOne(c => c.Empleado)
            .WithMany()
            .HasForeignKey(c => c.EmpleadoId);
    }
}
