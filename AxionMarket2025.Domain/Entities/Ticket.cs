using System;
using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class Ticket : EntityBase
{
    public string Numero { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid VentaId { get; set; }
    public Venta? Venta { get; set; }
    public decimal Total { get; set; }
    public EstadoTicket Estado { get; set; } = EstadoTicket.Emitido;
    public bool Pendiente { get; set; }
}
