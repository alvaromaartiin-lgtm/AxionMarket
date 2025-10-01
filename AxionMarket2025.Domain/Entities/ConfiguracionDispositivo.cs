using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class ConfiguracionDispositivo : EntityBase
{
    public TipoDispositivo Tipo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Puerto { get; set; }
    public bool Habilitado { get; set; } = true;
    public string? ConfiguracionExtra { get; set; }
}
