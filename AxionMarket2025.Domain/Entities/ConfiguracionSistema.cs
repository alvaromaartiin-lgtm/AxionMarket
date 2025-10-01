namespace AxionMarket2025.Domain.Entities;

public class ConfiguracionSistema : EntityBase
{
    public string Clave { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Protegido { get; set; }
}
