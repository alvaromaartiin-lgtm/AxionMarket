using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface ICajaService
{
    Task<Resultado<MovimientoCajaDto>> RegistrarMovimientoAsync(Guid empleadoId, decimal importe, string concepto, string tipo);
    Task<Resultado<IReadOnlyCollection<MovimientoCajaDto>>> ObtenerMovimientosAsync(DateTime? inicio, DateTime? fin);
    Task<Resultado<ConteoCajaDto>> RegistrarConteoAsync(Guid empleadoId, decimal inicial, decimal final, string? notas);
    Task<Resultado<IReadOnlyCollection<ConteoCajaDto>>> ObtenerConteosAsync(DateTime? inicio, DateTime? fin);
}
