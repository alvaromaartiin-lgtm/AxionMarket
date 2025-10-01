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

namespace AxionMarket2025.Application.Services.Proveedores;

public class ProveedorService : IProveedorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProveedorService> _logger;

    public ProveedorService(IUnitOfWork unitOfWork, ILogger<ProveedorService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<ProveedorDto>>> ObtenerTodosAsync()
    {
        try
        {
            var proveedores = await _unitOfWork.Proveedores.ListarAsync();
            var dto = proveedores
                .OrderBy(p => p.Nombre)
                .Select(p => new ProveedorDto(p.Id, p.Nombre, p.DocumentoFiscal, p.Telefono, p.CorreoElectronico, p.Direccion))
                .ToList();
            return Resultado<IReadOnlyCollection<ProveedorDto>>.Ok(dto, "Proveedores cargados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener proveedores");
            return Resultado<IReadOnlyCollection<ProveedorDto>>.Fallo("No fue posible obtener los proveedores", ex.Message);
        }
    }

    public async Task<Resultado<ProveedorDto>> GuardarAsync(ProveedorDto dto)
    {
        try
        {
            Proveedor? entidad = await _unitOfWork.Proveedores.ObtenerPorIdAsync(dto.Id);
            if (entidad is null)
            {
                entidad = new Proveedor
                {
                    Nombre = dto.Nombre.Trim(),
                    DocumentoFiscal = dto.DocumentoFiscal,
                    Telefono = dto.Telefono,
                    CorreoElectronico = dto.CorreoElectronico,
                    Direccion = dto.Direccion
                };
                await _unitOfWork.Proveedores.AgregarAsync(entidad);
            }
            else
            {
                entidad.Nombre = dto.Nombre.Trim();
                entidad.DocumentoFiscal = dto.DocumentoFiscal;
                entidad.Telefono = dto.Telefono;
                entidad.CorreoElectronico = dto.CorreoElectronico;
                entidad.Direccion = dto.Direccion;
                entidad.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Proveedores.Actualizar(entidad);
            }

            await _unitOfWork.GuardarCambiosAsync();
            var resultado = new ProveedorDto(entidad.Id, entidad.Nombre, entidad.DocumentoFiscal, entidad.Telefono, entidad.CorreoElectronico, entidad.Direccion);
            return Resultado<ProveedorDto>.Ok(resultado, "Proveedor guardado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar proveedor");
            return Resultado<ProveedorDto>.Fallo("No fue posible guardar el proveedor", ex.Message);
        }
    }

    public async Task<Resultado> EliminarAsync(Guid id)
    {
        try
        {
            var entidad = await _unitOfWork.Proveedores.ObtenerPorIdAsync(id);
            if (entidad is null)
            {
                return Resultado.Fallo("Proveedor no encontrado");
            }

            _unitOfWork.Proveedores.Eliminar(entidad);
            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Proveedor eliminado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar proveedor");
            return Resultado.Fallo("No fue posible eliminar el proveedor", ex.Message);
        }
    }
}
