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

namespace AxionMarket2025.Application.Services.Configuracion;

public class ConfiguracionService : IConfiguracionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConfiguracionService> _logger;

    public ConfiguracionService(IUnitOfWork unitOfWork, ILogger<ConfiguracionService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyCollection<ConfiguracionDto>>> ObtenerConfiguracionesAsync()
    {
        try
        {
            var configuraciones = await _unitOfWork.Configuraciones.ListarAsync();
            var dto = configuraciones
                .OrderBy(c => c.Clave)
                .Select(c => new ConfiguracionDto(c.Id, c.Clave, c.Valor, c.Descripcion, c.Protegido))
                .ToList();

            return Resultado<IReadOnlyCollection<ConfiguracionDto>>.Ok(dto, "Configuraciones cargadas correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener configuraciones");
            return Resultado<IReadOnlyCollection<ConfiguracionDto>>.Fallo("No fue posible cargar las configuraciones", ex.Message);
        }
    }

    public async Task<Resultado<ConfiguracionDto>> GuardarConfiguracionAsync(ConfiguracionDto dto)
    {
        try
        {
            var configuracion = await _unitOfWork.Configuraciones.ObtenerPorIdAsync(dto.Id);
            if (configuracion is null)
            {
                configuracion = new ConfiguracionSistema
                {
                    Clave = dto.Clave.Trim(),
                    Valor = dto.Valor,
                    Descripcion = dto.Descripcion,
                    Protegido = dto.Protegido
                };
                await _unitOfWork.Configuraciones.AgregarAsync(configuracion);
            }
            else
            {
                if (configuracion.Protegido && configuracion.Clave != dto.Clave)
                {
                    return Resultado<ConfiguracionDto>.Fallo("No se puede cambiar la clave de una configuración protegida.");
                }

                configuracion.Valor = dto.Valor;
                configuracion.Descripcion = dto.Descripcion;
                configuracion.Protegido = dto.Protegido;
                configuracion.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Configuraciones.Actualizar(configuracion);
            }

            await _unitOfWork.GuardarCambiosAsync();
            var resultado = new ConfiguracionDto(configuracion.Id, configuracion.Clave, configuracion.Valor, configuracion.Descripcion, configuracion.Protegido);
            return Resultado<ConfiguracionDto>.Ok(resultado, "Configuración guardada correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar configuración");
            return Resultado<ConfiguracionDto>.Fallo("No fue posible guardar la configuración", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<DispositivoDto>>> ObtenerDispositivosAsync()
    {
        try
        {
            var dispositivos = await _unitOfWork.Dispositivos.ListarAsync();
            var dto = dispositivos
                .OrderBy(d => d.Tipo)
                .Select(d => new DispositivoDto(d.Id, d.Tipo.ToString(), d.Nombre, d.Puerto, d.Habilitado, d.ConfiguracionExtra))
                .ToList();
            return Resultado<IReadOnlyCollection<DispositivoDto>>.Ok(dto, "Dispositivos cargados correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dispositivos");
            return Resultado<IReadOnlyCollection<DispositivoDto>>.Fallo("No fue posible cargar los dispositivos", ex.Message);
        }
    }

    public async Task<Resultado<DispositivoDto>> GuardarDispositivoAsync(DispositivoDto dto)
    {
        try
        {
            if (!Enum.TryParse<TipoDispositivo>(dto.Tipo, true, out var tipo))
            {
                return Resultado<DispositivoDto>.Fallo("Tipo de dispositivo no reconocido");
            }

            var dispositivo = await _unitOfWork.Dispositivos.ObtenerPorIdAsync(dto.Id);
            if (dispositivo is null)
            {
                dispositivo = new ConfiguracionDispositivo
                {
                    Tipo = tipo,
                    Nombre = dto.Nombre,
                    Puerto = dto.Puerto,
                    Habilitado = dto.Habilitado,
                    ConfiguracionExtra = dto.ConfiguracionExtra
                };
                await _unitOfWork.Dispositivos.AgregarAsync(dispositivo);
            }
            else
            {
                dispositivo.Tipo = tipo;
                dispositivo.Nombre = dto.Nombre;
                dispositivo.Puerto = dto.Puerto;
                dispositivo.Habilitado = dto.Habilitado;
                dispositivo.ConfiguracionExtra = dto.ConfiguracionExtra;
                dispositivo.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Dispositivos.Actualizar(dispositivo);
            }

            await _unitOfWork.GuardarCambiosAsync();

            var resultado = new DispositivoDto(dispositivo.Id, dispositivo.Tipo.ToString(), dispositivo.Nombre, dispositivo.Puerto, dispositivo.Habilitado, dispositivo.ConfiguracionExtra);
            return Resultado<DispositivoDto>.Ok(resultado, "Dispositivo guardado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar dispositivo");
            return Resultado<DispositivoDto>.Fallo("No fue posible guardar el dispositivo", ex.Message);
        }
    }
}
