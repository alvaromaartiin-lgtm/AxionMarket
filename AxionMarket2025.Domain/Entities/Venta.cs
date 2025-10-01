using System;
using System.Collections.Generic;
using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class Venta : EntityBase
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Descuentos { get; set; }
    public decimal Total { get; set; }
    public EstadoVenta Estado { get; set; } = EstadoVenta.Completada;
    public ICollection<LineaVenta> Lineas { get; set; } = new HashSet<LineaVenta>();
    public Ticket? Ticket { get; set; }
    public Factura? Factura { get; set; }
}
