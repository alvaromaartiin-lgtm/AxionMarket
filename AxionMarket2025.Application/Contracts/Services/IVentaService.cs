using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IVentaService
{
    Task<Resultado<VentaDto>> ProcesarVentaAsync(Guid empleadoId, Guid? clienteId, IEnumerable<(Guid articuloId, decimal cantidad, decimal descuento)> lineas, decimal? efectivoEntregado, bool generarFactura);
    Task<Resultado<IReadOnlyCollection<VentaDto>>> ObtenerVentasDelDiaAsync(DateTime fecha);
    Task<Resultado> ReembolsarVentaAsync(Guid ventaId, string motivo);
}
