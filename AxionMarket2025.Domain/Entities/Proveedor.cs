using System.Collections.Generic;

namespace AxionMarket2025.Domain.Entities;

public class Proveedor : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? DocumentoFiscal { get; set; }
    public string? Telefono { get; set; }
    public string? CorreoElectronico { get; set; }
    public string? Direccion { get; set; }
    public ICollection<MovimientoAlmacen> Movimientos { get; set; } = new HashSet<MovimientoAlmacen>();
    public ICollection<Factura> Facturas { get; set; } = new HashSet<Factura>();
}
