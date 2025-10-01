using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AxionMarket2025.Application.Services.Almacen;

public class AlmacenService : IAlmacenService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AlmacenService> _logger;

    public AlmacenService(IUnitOfWork unitOfWork, ILogger<AlmacenService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado> RegistrarEntradaAsync(Guid proveedorId, IEnumerable<(Guid articuloId, decimal cantidad, decimal costo)> lineas, string referencia)
    {
        try
        {
            var proveedor = await _unitOfWork.Proveedores.ObtenerPorIdAsync(proveedorId);
            if (proveedor is null)
            {
                return Resultado.Fallo("Proveedor no encontrado");
            }

            var listado = lineas?.ToList() ?? new List<(Guid articuloId, decimal cantidad, decimal costo)>();
            if (!listado.Any())
            {
                return Resultado.Fallo("Debe indicar al menos un artículo.");
            }

            foreach (var (articuloId, cantidad, costo) in listado)
            {
                var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(articuloId);
                if (articulo is null)
                {
                    return Resultado.Fallo("Artículo no encontrado", $"El artículo {articuloId} no existe.");
                }

                if (cantidad <= 0)
                {
                    return Resultado.Fallo("Cantidad inválida", $"La cantidad para {articulo.Nombre} debe ser mayor a cero.");
                }

                articulo.Existencias += cantidad;
                if (costo > 0)
                {
                    articulo.PrecioCosto = costo;
                }
                articulo.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Articulos.Actualizar(articulo);

                await _unitOfWork.MovimientosAlmacen.AgregarAsync(new MovimientoAlmacen
                {
                    ArticuloId = articulo.Id,
                    Cantidad = cantidad,
                    Tipo = TipoMovimientoAlmacen.Entrada,
                    Referencia = referencia,
                    ProveedorId = proveedorId,
                    EmpleadoId = null
                });
            }

            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Entrada de mercancía registrada correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar entrada de mercancía");
            return Resultado.Fallo("No fue posible registrar la entrada", ex.Message);
        }
    }

    public async Task<Resultado> RegularizarAsync(Guid articuloId, decimal cantidadReal, string motivo)
    {
        try
        {
            var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(articuloId);
            if (articulo is null)
            {
                return Resultado.Fallo("Artículo no encontrado");
            }

            var diferencia = cantidadReal - articulo.Existencias;
            articulo.Existencias = cantidadReal;
            articulo.ActualizadoEl = DateTime.UtcNow;
            _unitOfWork.Articulos.Actualizar(articulo);

            await _unitOfWork.MovimientosAlmacen.AgregarAsync(new MovimientoAlmacen
            {
                ArticuloId = articulo.Id,
                Cantidad = diferencia,
                Tipo = TipoMovimientoAlmacen.Ajuste,
                Referencia = string.IsNullOrWhiteSpace(motivo) ? "Regularización" : motivo
            });

            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Regularización registrada.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al regularizar almacén");
            return Resultado.Fallo("No fue posible regularizar el almacén", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>> ObtenerMovimientosAsync(DateTime? inicio, DateTime? fin)
    {
        try
        {
            var fechaInicio = inicio?.Date ?? DateTime.UtcNow.Date.AddMonths(-1);
            var fechaFin = fin?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

            var movimientos = await _unitOfWork.MovimientosAlmacen.BuscarAsync(m => m.Fecha >= fechaInicio && m.Fecha < fechaFin);
            var dto = movimientos
                .OrderByDescending(m => m.Fecha)
                .Select(m => new MovimientoAlmacenDto(
                    m.Id,
                    m.Fecha,
                    m.Articulo?.Nombre ?? string.Empty,
                    m.Tipo.ToString(),
                    m.Cantidad,
                    m.Referencia,
                    m.Empleado?.Nombre,
                    m.Proveedor?.Nombre))
                .ToList();

            return Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>.Ok(dto, "Movimientos obtenidos correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al recuperar movimientos de almacén");
            return Resultado<IReadOnlyCollection<MovimientoAlmacenDto>>.Fallo("No fue posible obtener los movimientos", ex.Message);
        }
    }
}
