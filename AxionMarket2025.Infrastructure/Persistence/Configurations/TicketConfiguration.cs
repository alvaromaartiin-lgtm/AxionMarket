using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AxionMarket2025.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.Property(t => t.Numero).HasMaxLength(64).IsRequired();
        builder.Property(t => t.Total).HasColumnType("decimal(18,2)");
        builder.HasOne(t => t.Venta)
            .WithOne(v => v.Ticket)
            .HasForeignKey<Ticket>(t => t.VentaId);
    }
}
