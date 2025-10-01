using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AxionMarket2025.Application.Services.Articulos;

public class ArticuloService : IArticuloService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ArticuloService> _logger;

    public ArticuloService(IUnitOfWork unitOfWork, ILogger<ArticuloService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<ArticuloDto>>> ObtenerTodosAsync()
    {
        try
        {
            var articulos = await _unitOfWork.Articulos.ListarAsync();
            var dto = articulos.Select(Mapear).ToList();
            return Resultado<IReadOnlyCollection<ArticuloDto>>.Ok(dto, "Artículos cargados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener artículos");
            return Resultado<IReadOnlyCollection<ArticuloDto>>.Fallo("No fue posible cargar los artículos", ex.Message);
        }
    }

        public async Task<Resultado<IReadOnlyCollection<ArticuloDto>>> BuscarAsync(string texto)
        {
            try
            {
                texto = texto?.Trim() ?? string.Empty;
                var resultados = await _unitOfWork.Articulos.BuscarAsync(a => a.Nombre.Contains(texto) || a.Codigo.Contains(texto));
                var dto = resultados.Select(Mapear).ToList();
                return Resultado<IReadOnlyCollection<ArticuloDto>>.Ok(dto, "Búsqueda completada.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar artículos");
                return Resultado<IReadOnlyCollection<ArticuloDto>>.Fallo("No fue posible realizar la búsqueda", ex.Message);
            }
        }

        public async Task<Resultado<IReadOnlyCollection<FamiliaArticuloDto>>> ObtenerFamiliasAsync()
        {
            try
            {
                var familias = await _unitOfWork.Familias.ListarAsync();
                var dto = familias.Select(f => new FamiliaArticuloDto(f.Id, f.Nombre, f.Descripcion)).ToList();
                return Resultado<IReadOnlyCollection<FamiliaArticuloDto>>.Ok(dto, "Familias cargadas correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener familias");
                return Resultado<IReadOnlyCollection<FamiliaArticuloDto>>.Fallo("No fue posible obtener las familias", ex.Message);
            }
        }

    public async Task<Resultado<ArticuloDto>> CrearAsync(ArticuloDto dto)
    {
        try
        {
            if (await _unitOfWork.Articulos.ExisteAsync(a => a.Codigo == dto.Codigo))
            {
                return Resultado<ArticuloDto>.Fallo("El código ya existe", "Ya hay un artículo con el mismo código.");
            }

            var entidad = new Articulo
            {
                Codigo = dto.Codigo.Trim(),
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion,
                PrecioVenta = dto.PrecioVenta,
                PrecioCosto = dto.PrecioCosto,
                Impuesto = dto.Impuesto,
                Existencias = dto.Existencias,
                CodigoBarras = dto.CodigoBarras,
                FamiliaId = dto.FamiliaId,
                Activo = dto.Activo
            };

            await _unitOfWork.Articulos.AgregarAsync(entidad);
            await _unitOfWork.GuardarCambiosAsync();

            return Resultado<ArticuloDto>.Ok(Mapear(entidad), "Artículo creado con éxito.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear artículo");
            return Resultado<ArticuloDto>.Fallo("No fue posible crear el artículo", ex.Message);
        }
    }

    public async Task<Resultado<ArticuloDto>> ActualizarAsync(ArticuloDto dto)
    {
        try
        {
            var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(dto.Id);
            if (articulo is null)
            {
                return Resultado<ArticuloDto>.Fallo("Artículo no encontrado");
            }

            articulo.Codigo = dto.Codigo.Trim();
            articulo.Nombre = dto.Nombre.Trim();
            articulo.Descripcion = dto.Descripcion;
            articulo.PrecioVenta = dto.PrecioVenta;
            articulo.PrecioCosto = dto.PrecioCosto;
            articulo.Impuesto = dto.Impuesto;
            articulo.Existencias = dto.Existencias;
            articulo.CodigoBarras = dto.CodigoBarras;
            articulo.FamiliaId = dto.FamiliaId;
            articulo.Activo = dto.Activo;
            articulo.ActualizadoEl = DateTime.UtcNow;

            _unitOfWork.Articulos.Actualizar(articulo);
            await _unitOfWork.GuardarCambiosAsync();

            return Resultado<ArticuloDto>.Ok(Mapear(articulo), "Artículo actualizado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar artículo");
            return Resultado<ArticuloDto>.Fallo("No fue posible actualizar el artículo", ex.Message);
        }
    }

    public async Task<Resultado> EliminarAsync(Guid id)
    {
        try
        {
            var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(id);
            if (articulo is null)
            {
                return Resultado.Fallo("Artículo no encontrado");
            }

            _unitOfWork.Articulos.Eliminar(articulo);
            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Artículo eliminado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar artículo");
            return Resultado.Fallo("No fue posible eliminar el artículo", ex.Message);
        }
    }

    public async Task<Resultado> AjustarInventarioAsync(Guid articuloId, decimal cantidad, string referencia)
    {
        try
        {
            var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(articuloId);
            if (articulo is null)
            {
                return Resultado.Fallo("Artículo no encontrado");
            }

            articulo.Existencias += cantidad;
            articulo.ActualizadoEl = DateTime.UtcNow;
            _unitOfWork.Articulos.Actualizar(articulo);

                var tipoMovimiento = cantidad >= 0 ? Domain.Enums.TipoMovimientoAlmacen.Entrada : Domain.Enums.TipoMovimientoAlmacen.Salida;

                var movimiento = new MovimientoAlmacen
                {
                    ArticuloId = articulo.Id,
                    Cantidad = cantidad,
                    Referencia = referencia,
                    Tipo = tipoMovimiento
                };

            await _unitOfWork.MovimientosAlmacen.AgregarAsync(movimiento);
            await _unitOfWork.GuardarCambiosAsync();

            return Resultado.Ok("Inventario actualizado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ajustar inventario");
            return Resultado.Fallo("No fue posible ajustar el inventario", ex.Message);
        }
    }

    private static ArticuloDto Mapear(Articulo articulo) => new(
        articulo.Id,
        articulo.Codigo,
        articulo.Nombre,
        articulo.Descripcion,
        articulo.PrecioVenta,
        articulo.PrecioCosto,
        articulo.Impuesto,
        articulo.Existencias,
        articulo.CodigoBarras,
        articulo.FamiliaId,
        articulo.Familia?.Nombre ?? string.Empty,
        articulo.Activo);
}
