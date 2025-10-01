using System;
using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class Factura : EntityBase
{
    public string Numero { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid VentaId { get; set; }
    public Venta? Venta { get; set; }
    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public decimal Total { get; set; }
    public decimal Impuestos { get; set; }
    public EstadoFactura Estado { get; set; } = EstadoFactura.Emitida;
}
