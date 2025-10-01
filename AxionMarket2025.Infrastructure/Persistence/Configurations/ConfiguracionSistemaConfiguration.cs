using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class ConfiguracionSistemaConfiguration : IEntityTypeConfiguration<ConfiguracionSistema>
{
    public void Configure(EntityTypeBuilder<ConfiguracionSistema> builder)
    {
        builder.ToTable("ConfiguracionesSistema");
        builder.HasIndex(c => c.Clave).IsUnique();
        builder.Property(c => c.Clave).HasMaxLength(128).IsRequired();
        builder.Property(c => c.Valor).HasMaxLength(512);
    }
}
