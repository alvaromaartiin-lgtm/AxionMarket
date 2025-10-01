using System.Collections.Generic;

namespace AxionMarket2025.Application.Common;

public class Resultado
{
    public bool Exitoso { get; init; }
    public string Mensaje { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Errores { get; init; } = new List<string>();

    public static Resultado Ok(string mensaje = "") => new() { Exitoso = true, Mensaje = mensaje };

    public static Resultado Fallo(string mensaje, params string[] errores) => new()
    {
        Exitoso = false,
        Mensaje = mensaje,
        Errores = errores
    };
}
