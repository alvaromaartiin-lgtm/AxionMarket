using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

    public interface IReporteService
    {
        Task<Resultado<IReadOnlyCollection<VentaDto>>> ListadoVentasAsync(DateTime? inicio, DateTime? fin);
        Task<Resultado<IReadOnlyCollection<MovimientoCajaDto>>> ListadoMovimientosCajaAsync(DateTime? inicio, DateTime? fin);
        Task<Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>> ListadoAlmacenAsync(DateTime? inicio, DateTime? fin);
        Task<Resultado<IReadOnlyCollection<FacturaDto>>> ListadoFacturasAsync(DateTime? inicio, DateTime? fin);
        Task<Resultado<IReadOnlyCollection<TicketDto>>> ListadoTicketsAsync(DateTime? inicio, DateTime? fin, bool soloPendientes);
        Task<Resultado<ResumenAnualDto>> ObtenerResumenAnualAsync(int anio);
        Task<Resultado<decimal>> ObtenerFacturacionGlobalAsync(int anio);
        Task<Resultado<decimal>> ObtenerTotalImpuestosAsync(int anio);
        Task<Resultado<decimal>> ObtenerBeneficioTotalAsync(int anio);
        Task<Resultado<IReadOnlyCollection<string>>> ListadoAccesosAsync(DateTime? inicio, DateTime? fin);
    }
