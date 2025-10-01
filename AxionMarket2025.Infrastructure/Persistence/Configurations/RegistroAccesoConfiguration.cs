using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class RegistroAccesoConfiguration : IEntityTypeConfiguration<RegistroAcceso>
{
    public void Configure(EntityTypeBuilder<RegistroAcceso> builder)
    {
        builder.ToTable("RegistrosAcceso");
        builder.Property(r => r.Usuario).HasMaxLength(120).IsRequired();
        builder.Property(r => r.Accion).HasMaxLength(256).IsRequired();
    }
}
