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

namespace AxionMarket2025.Application.Services.Empleados;

public class EmpleadoService : IEmpleadoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EmpleadoService> _logger;

    public EmpleadoService(IUnitOfWork unitOfWork, ILogger<EmpleadoService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<EmpleadoDto>>> ObtenerTodosAsync()
    {
        try
        {
            var empleados = await _unitOfWork.Empleados.ListarAsync();
            var dto = empleados
                .OrderBy(e => e.Nombre)
                .Select(e => new EmpleadoDto(e.Id, e.Nombre, e.Cargo, e.Telefono, e.CorreoElectronico, e.Activo))
                .ToList();
            return Resultado<IReadOnlyCollection<EmpleadoDto>>.Ok(dto, "Dependientes cargados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dependientes");
            return Resultado<IReadOnlyCollection<EmpleadoDto>>.Fallo("No fue posible obtener los dependientes", ex.Message);
        }
    }

    public async Task<Resultado<EmpleadoDto>> GuardarAsync(EmpleadoDto dto)
    {
        try
        {
            Empleado? entidad = await _unitOfWork.Empleados.ObtenerPorIdAsync(dto.Id);
            if (entidad is null)
            {
                entidad = new Empleado
                {
                    Nombre = dto.Nombre.Trim(),
                    Cargo = dto.Cargo,
                    Telefono = dto.Telefono,
                    CorreoElectronico = dto.CorreoElectronico,
                    Activo = dto.Activo
                };
                await _unitOfWork.Empleados.AgregarAsync(entidad);
            }
            else
            {
                entidad.Nombre = dto.Nombre.Trim();
                entidad.Cargo = dto.Cargo;
                entidad.Telefono = dto.Telefono;
                entidad.CorreoElectronico = dto.CorreoElectronico;
                entidad.Activo = dto.Activo;
                entidad.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Empleados.Actualizar(entidad);
            }

            await _unitOfWork.GuardarCambiosAsync();
            var resultado = new EmpleadoDto(entidad.Id, entidad.Nombre, entidad.Cargo, entidad.Telefono, entidad.CorreoElectronico, entidad.Activo);
            return Resultado<EmpleadoDto>.Ok(resultado, "Dependiente guardado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar dependiente");
            return Resultado<EmpleadoDto>.Fallo("No fue posible guardar el dependiente", ex.Message);
        }
    }

    public async Task<Resultado> ActivarAsync(Guid id, bool activo)
    {
        try
        {
            var entidad = await _unitOfWork.Empleados.ObtenerPorIdAsync(id);
            if (entidad is null)
            {
                return Resultado.Fallo("Dependiente no encontrado");
            }

            entidad.Activo = activo;
            entidad.ActualizadoEl = DateTime.UtcNow;
            _unitOfWork.Empleados.Actualizar(entidad);
            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Estado actualizado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado del dependiente");
            return Resultado.Fallo("No fue posible actualizar el estado", ex.Message);
        }
    }
}
