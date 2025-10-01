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

namespace AxionMarket2025.Application.Services.Clientes;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ClienteService> _logger;

    public ClienteService(IUnitOfWork unitOfWork, ILogger<ClienteService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<ClienteDto>>> ObtenerTodosAsync()
    {
        try
        {
            var clientes = await _unitOfWork.Clientes.ListarAsync();
            var dto = clientes
                .OrderBy(c => c.Nombre)
                .Select(c => new ClienteDto(c.Id, c.Nombre, c.DocumentoFiscal, c.Telefono, c.CorreoElectronico, c.Direccion, c.PuntosFidelidad))
                .ToList();
            return Resultado<IReadOnlyCollection<ClienteDto>>.Ok(dto, "Clientes cargados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener clientes");
            return Resultado<IReadOnlyCollection<ClienteDto>>.Fallo("No fue posible obtener los clientes", ex.Message);
        }
    }

    public async Task<Resultado<ClienteDto>> GuardarAsync(ClienteDto dto)
    {
        try
        {
            Cliente? entidad = await _unitOfWork.Clientes.ObtenerPorIdAsync(dto.Id);
            if (entidad is null)
            {
                entidad = new Cliente
                {
                    Nombre = dto.Nombre.Trim(),
                    DocumentoFiscal = dto.DocumentoFiscal,
                    Telefono = dto.Telefono,
                    CorreoElectronico = dto.CorreoElectronico,
                    Direccion = dto.Direccion,
                    PuntosFidelidad = dto.PuntosFidelidad
                };
                await _unitOfWork.Clientes.AgregarAsync(entidad);
            }
            else
            {
                entidad.Nombre = dto.Nombre.Trim();
                entidad.DocumentoFiscal = dto.DocumentoFiscal;
                entidad.Telefono = dto.Telefono;
                entidad.CorreoElectronico = dto.CorreoElectronico;
                entidad.Direccion = dto.Direccion;
                entidad.PuntosFidelidad = dto.PuntosFidelidad;
                entidad.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Clientes.Actualizar(entidad);
            }

            await _unitOfWork.GuardarCambiosAsync();

            var resultado = new ClienteDto(entidad.Id, entidad.Nombre, entidad.DocumentoFiscal, entidad.Telefono, entidad.CorreoElectronico, entidad.Direccion, entidad.PuntosFidelidad);
            return Resultado<ClienteDto>.Ok(resultado, "Cliente guardado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar cliente");
            return Resultado<ClienteDto>.Fallo("No fue posible guardar el cliente", ex.Message);
        }
    }

    public async Task<Resultado> EliminarAsync(Guid id)
    {
        try
        {
            var entidad = await _unitOfWork.Clientes.ObtenerPorIdAsync(id);
            if (entidad is null)
            {
                return Resultado.Fallo("Cliente no encontrado");
            }

            _unitOfWork.Clientes.Eliminar(entidad);
            await _unitOfWork.GuardarCambiosAsync();
            return Resultado.Ok("Cliente eliminado satisfactoriamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar cliente");
            return Resultado.Fallo("No fue posible eliminar el cliente", ex.Message);
        }
    }
}
