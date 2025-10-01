using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IAlmacenService
{
    Task<Resultado> RegistrarEntradaAsync(Guid proveedorId, IEnumerable<(Guid articuloId, decimal cantidad, decimal costo)> lineas, string referencia);
    Task<Resultado> RegularizarAsync(Guid articuloId, decimal cantidadReal, string motivo);
    Task<Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>> ObtenerMovimientosAsync(DateTime? inicio, DateTime? fin);
}
