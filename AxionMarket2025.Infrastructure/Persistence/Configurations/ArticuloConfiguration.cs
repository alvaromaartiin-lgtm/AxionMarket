using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class ArticuloConfiguration : IEntityTypeConfiguration<Articulo>
{
    public void Configure(EntityTypeBuilder<Articulo> builder)
    {
        builder.ToTable("Articulos");
        builder.HasIndex(a => a.Codigo).IsUnique();
        builder.Property(a => a.Codigo).HasMaxLength(32).IsRequired();
        builder.Property(a => a.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(a => a.Impuesto).HasColumnType("decimal(18,2)");
        builder.Property(a => a.PrecioVenta).HasColumnType("decimal(18,2)");
        builder.Property(a => a.PrecioCosto).HasColumnType("decimal(18,2)");
        builder.Property(a => a.Existencias).HasColumnType("decimal(18,2)");
        builder.HasOne(a => a.Familia)
            .WithMany(f => f.Articulos)
            .HasForeignKey(a => a.FamiliaId);
    }
}
