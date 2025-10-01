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

public partial class EmpleadosViewModel : ViewModelBase
{
    private readonly IEmpleadoService _empleadoService;

    public ObservableCollection<EmpleadoDto> Empleados { get; } = new();

    [ObservableProperty]
    private EmpleadoDto? empleadoSeleccionado;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string? cargo;

    [ObservableProperty]
    private string? telefono;

    [ObservableProperty]
    private string? correo;

    [ObservableProperty]
    private bool activo = true;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand GuardarCommand { get; }
    public IAsyncRelayCommand CambiarEstadoCommand { get; }
    public IRelayCommand NuevoCommand { get; }

    public EmpleadosViewModel(IEmpleadoService empleadoService)
    {
        _empleadoService = empleadoService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        CambiarEstadoCommand = new AsyncRelayCommand(CambiarEstadoAsync);
        NuevoCommand = new RelayCommand(Nuevo);
        _ = CargarAsync();
    }

    partial void OnEmpleadoSeleccionadoChanged(EmpleadoDto? value)
    {
        if (value is null)
        {
            return;
        }

        Nombre = value.Nombre;
        Cargo = value.Cargo;
        Telefono = value.Telefono;
        Correo = value.CorreoElectronico;
        Activo = value.Activo;
    }

    private async Task CargarAsync()
    {
        var resultado = await _empleadoService.ObtenerTodosAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los dependientes", resultado.Mensaje);
            return;
        }

        Empleados.Clear();
        foreach (var empleado in resultado.Datos!)
        {
            Empleados.Add(empleado);
        }
    }

    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MostrarError("Datos incompletos", "El nombre es obligatorio.");
            return;
        }

        var dto = new EmpleadoDto(
            EmpleadoSeleccionado?.Id ?? Guid.Empty,
            Nombre.Trim(),
            Cargo,
            Telefono,
            Correo,
            Activo);

        var resultado = await _empleadoService.GuardarAsync(dto);
        if (!resultado.Exitoso || resultado.Datos is null)
        {
            MostrarError("No fue posible guardar al dependiente", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        EmpleadoSeleccionado = Empleados.FirstOrDefault(e => e.Id == resultado.Datos.Id);
    }

    private async Task CambiarEstadoAsync()
    {
        if (EmpleadoSeleccionado is null)
        {
            MostrarError("Seleccione un dependiente", "Seleccione un registro para cambiar el estado.");
            return;
        }

        var nuevoEstado = !EmpleadoSeleccionado.Activo;
        var resultado = await _empleadoService.ActivarAsync(EmpleadoSeleccionado.Id, nuevoEstado);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible cambiar el estado", resultado.Mensaje);
            return;
        }

        await CargarAsync();
    }

    private void Nuevo()
    {
        EmpleadoSeleccionado = null;
        Nombre = string.Empty;
        Cargo = null;
        Telefono = null;
        Correo = null;
        Activo = true;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
