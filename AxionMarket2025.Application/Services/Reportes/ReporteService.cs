using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AxionMarket2025.Application.Services.Reportes;

public class ReporteService : IReporteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReporteService> _logger;

    public ReporteService(IUnitOfWork unitOfWork, ILogger<ReporteService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<VentaDto>>> ListadoVentasAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var ventas = await _unitOfWork.Reportes.ObtenerVentasAsync(inicio, fin);
            var dto = ventas
                .OrderByDescending(v => v.Fecha)
                .Select(v => new VentaDto(
                    v.Id,
                    v.Fecha,
                    v.Empleado?.Nombre ?? string.Empty,
                    v.Cliente?.Nombre,
                    v.Subtotal,
                    v.Impuestos,
                    v.Descuentos,
                    v.Total,
                    v.Estado.ToString(),
                    v.Lineas.Select(l => new LineaVentaDto(l.ArticuloId, l.Articulo?.Nombre ?? string.Empty, l.Cantidad, l.PrecioUnitario, l.Descuento, l.Impuesto, l.TotalLinea)).ToList(),
                    v.Ticket?.Numero,
                    v.Factura?.Numero))
                .ToList();

            return Resultado<IReadOnlyCollection<VentaDto>>.Ok(dto, "Ventas recuperadas correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar listado de ventas");
            return Resultado<IReadOnlyCollection<VentaDto>>.Fallo("No fue posible generar el listado", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<MovimientoCajaDto>>> ListadoMovimientosCajaAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var movimientos = await _unitOfWork.Reportes.ObtenerMovimientosCajaAsync(inicio, fin);
            var dto = movimientos
                .OrderByDescending(m => m.Fecha)
                .Select(m => new MovimientoCajaDto(m.Id, m.Fecha, m.Empleado?.Nombre ?? string.Empty, m.Tipo.ToString(), m.Importe, m.Concepto))
                .ToList();

            return Resultado<IReadOnlyCollection<MovimientoCajaDto>>.Ok(dto, "Movimientos de caja generados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar listado de caja");
            return Resultado<IReadOnlyCollection<MovimientoCajaDto>>.Fallo("No fue posible generar el listado", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>> ListadoAlmacenAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var movimientos = await _unitOfWork.Reportes.ObtenerMovimientosAlmacenAsync(inicio, fin);
            var dto = movimientos
                .OrderByDescending(m => m.Fecha)
                .Select(m => new MovimientoAlmacenDto(m.Id, m.Fecha, m.Articulo?.Nombre ?? string.Empty, m.Tipo.ToString(), m.Cantidad, m.Referencia, m.Empleado?.Nombre, m.Proveedor?.Nombre))
                .ToList();
            return Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>.Ok(dto, "Movimientos de almacén generados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar listado de almacén");
            return Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>.Fallo("No fue posible generar el listado", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<FacturaDto>>> ListadoFacturasAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var facturas = await _unitOfWork.Reportes.ObtenerFacturasAsync(inicio, fin);
            var dto = facturas
                .OrderByDescending(f => f.Fecha)
                .Select(f => new FacturaDto(f.Id, f.Numero, f.Fecha, f.Cliente?.Nombre, f.Total, f.Impuestos, f.Estado.ToString()))
                .ToList();
            return Resultado<IReadOnlyCollection<FacturaDto>>.Ok(dto, "Facturas generadas correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar listado de facturas");
            return Resultado<IReadOnlyCollection<FacturaDto>>.Fallo("No fue posible generar el listado", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<TicketDto>>> ListadoTicketsAsync(DateTime? inicio, DateTime? fin, bool soloPendientes)
    {
        try
        {
            var tickets = await _unitOfWork.Reportes.ObtenerTicketsAsync(inicio, fin, soloPendientes);
            var dto = tickets
                .OrderByDescending(t => t.Fecha)
                .Select(t => new TicketDto(t.Id, t.Numero, t.Fecha, t.Total, t.Estado.ToString(), t.Pendiente))
                .ToList();
            return Resultado<IReadOnlyCollection<TicketDto>>.Ok(dto, "Tickets generados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar listado de tickets");
            return Resultado<IReadOnlyCollection<TicketDto>>.Fallo("No fue posible generar el listado", ex.Message);
        }
    }

    public async Task<Resultado<ResumenAnualDto>> ObtenerResumenAnualAsync(int anio)
    {
        try
        {
            var fechaInicio = new DateTime(anio, 1, 1);
            var fechaFin = fechaInicio.AddYears(1);

            var ventas = await _unitOfWork.Reportes.ObtenerVentasAsync(fechaInicio, fechaFin);
            var movimientos = await _unitOfWork.Reportes.ObtenerMovimientosAlmacenAsync(fechaInicio, fechaFin);

            decimal totalVentas = ventas.Sum(v => v.Total);
            decimal impuestos = ventas.Sum(v => v.Impuestos);
            decimal compras = movimientos
                .Where(m => m.Tipo == TipoMovimientoAlmacen.Entrada && m.ProveedorId.HasValue)
                .Sum(m => Math.Abs(m.Cantidad) * (m.Articulo?.PrecioCosto ?? 0m));

            var dto = new ResumenAnualDto(anio, totalVentas, compras, impuestos, totalVentas - compras);
            return Resultado<ResumenAnualDto>.Ok(dto, "Resumen anual generado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar resumen anual");
            return Resultado<ResumenAnualDto>.Fallo("No fue posible generar el resumen anual", ex.Message);
        }
    }

    public async Task<Resultado<decimal>> ObtenerFacturacionGlobalAsync(int anio)
    {
        try
        {
            var fechaInicio = new DateTime(anio, 1, 1);
            var fechaFin = fechaInicio.AddYears(1);
            var ventas = await _unitOfWork.Reportes.ObtenerVentasAsync(fechaInicio, fechaFin);
            var total = ventas.Sum(v => v.Total);
            return Resultado<decimal>.Ok(total, "Facturación global calculada.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular facturación global");
            return Resultado<decimal>.Fallo("No fue posible calcular la facturación", ex.Message);
        }
    }

    public async Task<Resultado<decimal>> ObtenerTotalImpuestosAsync(int anio)
    {
        try
        {
            var fechaInicio = new DateTime(anio, 1, 1);
            var fechaFin = fechaInicio.AddYears(1);
            var ventas = await _unitOfWork.Reportes.ObtenerVentasAsync(fechaInicio, fechaFin);
            var impuestos = ventas.Sum(v => v.Impuestos);
            return Resultado<decimal>.Ok(impuestos, "Total de impuestos calculado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular impuestos");
            return Resultado<decimal>.Fallo("No fue posible calcular los impuestos", ex.Message);
        }
    }

    public async Task<Resultado<decimal>> ObtenerBeneficioTotalAsync(int anio)
    {
        try
        {
            var resumen = await ObtenerResumenAnualAsync(anio);
            if (!resumen.Exitoso || resumen.Datos is null)
            {
                return Resultado<decimal>.Fallo(resumen.Mensaje, resumen.Errores.ToArray());
            }

            return Resultado<decimal>.Ok(resumen.Datos.Beneficio, "Beneficio total calculado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular beneficio total");
            return Resultado<decimal>.Fallo("No fue posible calcular el beneficio", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<string>>> ListadoAccesosAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var fechaInicio = inicio?.Date ?? DateTime.UtcNow.Date.AddDays(-30);
            var fechaFin = fin?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

            var registros = await _unitOfWork.RegistrosAcceso.BuscarAsync(r => r.Fecha >= fechaInicio && r.Fecha < fechaFin);
            var dto = registros
                .OrderByDescending(r => r.Fecha)
                .Select(r => $"{r.Fecha.ToLocalTime():dd/MM/yyyy HH:mm} - {r.Usuario}: {r.Accion} ({r.Detalles})")
                .ToList();
            return Resultado<IReadOnlyCollection<string>>.Ok(dto, "Registro de accesos generado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar registro de accesos");
            return Resultado<IReadOnlyCollection<string>>.Fallo("No fue posible generar el registro", ex.Message);
        }
    }
}
