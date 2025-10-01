using System.Collections.Generic;

namespace AxionMarket2025.Domain.Entities;

public class FamiliaArticulo : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public ICollection<Articulo> Articulos { get; set; } = new HashSet<Articulo>();
}
