using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class ConfiguracionViewModel : ViewModelBase
{
    private readonly IConfiguracionService _configuracionService;

    public ObservableCollection<ConfiguracionDto> Configuraciones { get; } = new();
    public ObservableCollection<DispositivoDto> Dispositivos { get; } = new();

    [ObservableProperty]
    private ConfiguracionDto? configuracionSeleccionada;

    [ObservableProperty]
    private DispositivoDto? dispositivoSeleccionado;

    [ObservableProperty]
    private string clave = string.Empty;

    [ObservableProperty]
    private string valor = string.Empty;

    [ObservableProperty]
    private string? descripcion;

    [ObservableProperty]
    private bool protegido;

    [ObservableProperty]
    private string dispositivoTipo = "ImpresoraTicket";

    [ObservableProperty]
    private string dispositivoNombre = string.Empty;

    [ObservableProperty]
    private string? dispositivoPuerto;

    [ObservableProperty]
    private bool dispositivoHabilitado = true;

    [ObservableProperty]
    private string? dispositivoConfiguracion;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand GuardarConfiguracionCommand { get; }
    public IAsyncRelayCommand GuardarDispositivoCommand { get; }
    public IRelayCommand NuevaConfiguracionCommand { get; }
    public IRelayCommand NuevoDispositivoCommand { get; }

    public ConfiguracionViewModel(IConfiguracionService configuracionService)
    {
        _configuracionService = configuracionService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        GuardarConfiguracionCommand = new AsyncRelayCommand(GuardarConfiguracionAsync);
        GuardarDispositivoCommand = new AsyncRelayCommand(GuardarDispositivoAsync);
        NuevaConfiguracionCommand = new RelayCommand(NuevaConfiguracion);
        NuevoDispositivoCommand = new RelayCommand(NuevoDispositivo);
        _ = CargarAsync();
    }

    partial void OnConfiguracionSeleccionadaChanged(ConfiguracionDto? value)
    {
        if (value is null)
        {
            return;
        }

        Clave = value.Clave;
        Valor = value.Valor;
        Descripcion = value.Descripcion;
        Protegido = value.Protegido;
    }

    partial void OnDispositivoSeleccionadoChanged(DispositivoDto? value)
    {
        if (value is null)
        {
            return;
        }

        DispositivoTipo = value.Tipo;
        DispositivoNombre = value.Nombre;
        DispositivoPuerto = value.Puerto;
        DispositivoHabilitado = value.Habilitado;
        DispositivoConfiguracion = value.ConfiguracionExtra;
    }

    private async Task CargarAsync()
    {
        var configuraciones = await _configuracionService.ObtenerConfiguracionesAsync();
        if (!configuraciones.Exitoso)
        {
            MostrarError("No se pudieron cargar las configuraciones", configuraciones.Mensaje);
        }
        else
        {
            Configuraciones.Clear();
            foreach (var item in configuraciones.Datos!)
            {
                Configuraciones.Add(item);
            }
        }

        var dispositivos = await _configuracionService.ObtenerDispositivosAsync();
        if (!dispositivos.Exitoso)
        {
            MostrarError("No se pudieron cargar los dispositivos", dispositivos.Mensaje);
        }
        else
        {
            Dispositivos.Clear();
            foreach (var dispositivo in dispositivos.Datos!)
            {
                Dispositivos.Add(dispositivo);
            }
        }
    }

    private async Task GuardarConfiguracionAsync()
    {
        if (string.IsNullOrWhiteSpace(Clave))
        {
            MostrarError("Datos incompletos", "La clave es obligatoria.");
            return;
        }

        var dto = new ConfiguracionDto(ConfiguracionSeleccionada?.Id ?? Guid.Empty, Clave.Trim(), Valor, Descripcion, Protegido);
        var resultado = await _configuracionService.GuardarConfiguracionAsync(dto);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible guardar la configuración", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        ConfiguracionSeleccionada = Configuraciones.FirstOrDefault(c => c.Id == resultado.Datos.Id);
    }

    private async Task GuardarDispositivoAsync()
    {
        if (string.IsNullOrWhiteSpace(DispositivoNombre))
        {
            MostrarError("Datos incompletos", "El nombre del dispositivo es obligatorio.");
            return;
        }

        var dto = new DispositivoDto(
            DispositivoSeleccionado?.Id ?? Guid.Empty,
            DispositivoTipo,
            DispositivoNombre,
            DispositivoPuerto,
            DispositivoHabilitado,
            DispositivoConfiguracion);

        var resultado = await _configuracionService.GuardarDispositivoAsync(dto);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible guardar el dispositivo", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        DispositivoSeleccionado = Dispositivos.FirstOrDefault(d => d.Id == resultado.Datos.Id);
    }

    private void NuevaConfiguracion()
    {
        ConfiguracionSeleccionada = null;
        Clave = string.Empty;
        Valor = string.Empty;
        Descripcion = null;
        Protegido = false;
    }

    private void NuevoDispositivo()
    {
        DispositivoSeleccionado = null;
        DispositivoTipo = "ImpresoraTicket";
        DispositivoNombre = string.Empty;
        DispositivoPuerto = null;
        DispositivoHabilitado = true;
        DispositivoConfiguracion = null;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
