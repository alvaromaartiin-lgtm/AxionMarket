using System.Collections.Generic;

namespace AxionMarket2025.Domain.Entities;

public class Cliente : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? DocumentoFiscal { get; set; }
    public string? Telefono { get; set; }
    public string? CorreoElectronico { get; set; }
    public string? Direccion { get; set; }
    public decimal PuntosFidelidad { get; set; }
    public ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    public ICollection<Factura> Facturas { get; set; } = new HashSet<Factura>();
}
