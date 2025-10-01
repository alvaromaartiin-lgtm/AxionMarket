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

public partial class ProveedoresViewModel : ViewModelBase
{
    private readonly IProveedorService _proveedorService;

    public ObservableCollection<ProveedorDto> Proveedores { get; } = new();

    [ObservableProperty]
    private ProveedorDto? proveedorSeleccionado;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string? documento;

    [ObservableProperty]
    private string? telefono;

    [ObservableProperty]
    private string? correo;

    [ObservableProperty]
    private string? direccion;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand GuardarCommand { get; }
    public IAsyncRelayCommand EliminarCommand { get; }
    public IRelayCommand NuevoCommand { get; }

    public ProveedoresViewModel(IProveedorService proveedorService)
    {
        _proveedorService = proveedorService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync);
        NuevoCommand = new RelayCommand(Nuevo);
        _ = CargarAsync();
    }

    partial void OnProveedorSeleccionadoChanged(ProveedorDto? value)
    {
        if (value is null)
        {
            return;
        }

        Nombre = value.Nombre;
        Documento = value.DocumentoFiscal;
        Telefono = value.Telefono;
        Correo = value.CorreoElectronico;
        Direccion = value.Direccion;
    }

    private async Task CargarAsync()
    {
        var resultado = await _proveedorService.ObtenerTodosAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los proveedores", resultado.Mensaje);
            return;
        }

        Proveedores.Clear();
        foreach (var proveedor in resultado.Datos!)
        {
            Proveedores.Add(proveedor);
        }
    }

    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MostrarError("Datos incompletos", "El nombre es obligatorio.");
            return;
        }

        var dto = new ProveedorDto(
            ProveedorSeleccionado?.Id ?? Guid.Empty,
            Nombre.Trim(),
            Documento,
            Telefono,
            Correo,
            Direccion);

        var resultado = await _proveedorService.GuardarAsync(dto);
        if (!resultado.Exitoso || resultado.Datos is null)
        {
            MostrarError("No fue posible guardar el proveedor", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        ProveedorSeleccionado = Proveedores.FirstOrDefault(p => p.Id == resultado.Datos.Id);
    }

    private async Task EliminarAsync()
    {
        if (ProveedorSeleccionado is null)
        {
            MostrarError("Seleccione un proveedor", "Elija un proveedor para eliminar.");
            return;
        }

        if (MessageBox.Show($"¿Eliminar al proveedor {ProveedorSeleccionado.Nombre}?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        var resultado = await _proveedorService.EliminarAsync(ProveedorSeleccionado.Id);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible eliminar el proveedor", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        Nuevo();
    }

    private void Nuevo()
    {
        ProveedorSeleccionado = null;
        Nombre = string.Empty;
        Documento = null;
        Telefono = null;
        Correo = null;
        Direccion = null;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
