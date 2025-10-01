using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class ConfiguracionDispositivoConfiguration : IEntityTypeConfiguration<ConfiguracionDispositivo>
{
    public void Configure(EntityTypeBuilder<ConfiguracionDispositivo> builder)
    {
        builder.ToTable("ConfiguracionesDispositivos");
        builder.Property(d => d.Nombre).HasMaxLength(120).IsRequired();
    }
}
