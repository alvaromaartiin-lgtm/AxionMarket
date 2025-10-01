using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class FamiliaArticuloConfiguration : IEntityTypeConfiguration<FamiliaArticulo>
{
    public void Configure(EntityTypeBuilder<FamiliaArticulo> builder)
    {
        builder.ToTable("Familias");
        builder.Property(f => f.Nombre).HasMaxLength(120).IsRequired();
    }
}
