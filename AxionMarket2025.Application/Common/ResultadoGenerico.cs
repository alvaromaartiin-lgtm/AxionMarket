using System.Collections.Generic;

namespace AxionMarket2025.Application.Common;

public class Resultado<T> : Resultado
{
    public T? Datos { get; init; }

    public static Resultado<T> Ok(T datos, string mensaje = "") => new()
    {
        Exitoso = true,
        Mensaje = mensaje,
        Datos = datos
    };

    public static new Resultado<T> Fallo(string mensaje, params string[] errores) => new()
    {
        Exitoso = false,
        Mensaje = mensaje,
        Errores = errores
    };
}
