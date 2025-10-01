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

namespace AxionMarket2025.Application.Services.Caja;

public class CajaService : ICajaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CajaService> _logger;

    public CajaService(IUnitOfWork unitOfWork, ILogger<CajaService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<MovimientoCajaDto>> RegistrarMovimientoAsync(Guid empleadoId, decimal importe, string concepto, string tipo)
    {
        try
        {
            if (!Enum.TryParse<TipoMovimientoCaja>(tipo, true, out var tipoMovimiento))
            {
                return Resultado<MovimientoCajaDto>.Fallo("Tipo de movimiento inválido");
            }

            if (importe == 0)
            {
                return Resultado<MovimientoCajaDto>.Fallo("El importe no puede ser cero");
            }

            var empleado = await _unitOfWork.Empleados.ObtenerPorIdAsync(empleadoId);
            if (empleado is null)
            {
                return Resultado<MovimientoCajaDto>.Fallo("Dependiente no encontrado");
            }

            var movimiento = new MovimientoCaja
            {
                EmpleadoId = empleadoId,
                Importe = importe,
                Tipo = tipoMovimiento,
                Concepto = concepto
            };

            await _unitOfWork.MovimientosCaja.AgregarAsync(movimiento);
            await _unitOfWork.GuardarCambiosAsync();

            var dto = new MovimientoCajaDto(movimiento.Id, movimiento.Fecha, empleado.Nombre, movimiento.Tipo.ToString(), movimiento.Importe, movimiento.Concepto);
            return Resultado<MovimientoCajaDto>.Ok(dto, "Movimiento registrado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar movimiento de caja");
            return Resultado<MovimientoCajaDto>.Fallo("No fue posible registrar el movimiento", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<MovimientoCajaDto>>> ObtenerMovimientosAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var fechaInicio = inicio?.Date ?? DateTime.UtcNow.Date.AddDays(-7);
            var fechaFin = fin?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

            var movimientos = await _unitOfWork.MovimientosCaja.ObtenerPorRangoFechasAsync(fechaInicio, fechaFin);
            var dto = movimientos
                .OrderByDescending(m => m.Fecha)
                .Select(m => new MovimientoCajaDto(m.Id, m.Fecha, m.Empleado?.Nombre ?? string.Empty, m.Tipo.ToString(), m.Importe, m.Concepto))
                .ToList();

            return Resultado<IReadOnlyCollection<MovimientoCajaDto>>.Ok(dto, "Movimientos recuperados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener movimientos de caja");
            return Resultado<IReadOnlyCollection<MovimientoCajaDto>>.Fallo("No fue posible obtener los movimientos", ex.Message);
        }
    }

    public async Task<Resultado<ConteoCajaDto>> RegistrarConteoAsync(Guid empleadoId, decimal inicial, decimal final, string? notas)
    {
        try
        {
            var empleado = await _unitOfWork.Empleados.ObtenerPorIdAsync(empleadoId);
            if (empleado is null)
            {
                return Resultado<ConteoCajaDto>.Fallo("Dependiente no encontrado");
            }

            var conteo = new ConteoCaja
            {
                EmpleadoId = empleadoId,
                EfectivoInicial = inicial,
                EfectivoFinal = final,
                Diferencia = final - inicial,
                Notas = notas
            };

            await _unitOfWork.ConteosCaja.AgregarAsync(conteo);
            await _unitOfWork.GuardarCambiosAsync();

            var dto = new ConteoCajaDto(conteo.Id, conteo.Fecha, empleado.Nombre, conteo.EfectivoInicial, conteo.EfectivoFinal, conteo.Diferencia, conteo.Notas);
            return Resultado<ConteoCajaDto>.Ok(dto, "Arqueo registrado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar arqueo de caja");
            return Resultado<ConteoCajaDto>.Fallo("No fue posible registrar el arqueo", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<ConteoCajaDto>>> ObtenerConteosAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var fechaInicio = inicio?.Date ?? DateTime.UtcNow.Date.AddMonths(-1);
            var fechaFin = fin?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

            var conteos = await _unitOfWork.ConteosCaja.ObtenerPorRangoFechasAsync(fechaInicio, fechaFin);
            var dto = conteos
                .OrderByDescending(c => c.Fecha)
                .Select(c => new ConteoCajaDto(c.Id, c.Fecha, c.Empleado?.Nombre ?? string.Empty, c.EfectivoInicial, c.EfectivoFinal, c.Diferencia, c.Notas))
                .ToList();

            return Resultado<IReadOnlyCollection<ConteoCajaDto>>.Ok(dto, "Arqueos recuperados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener arqueos de caja");
            return Resultado<IReadOnlyCollection<ConteoCajaDto>>.Fallo("No fue posible obtener los arqueos", ex.Message);
        }
    }
}
