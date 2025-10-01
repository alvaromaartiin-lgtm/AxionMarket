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

public partial class ClientesViewModel : ViewModelBase
{
    private readonly IClienteService _clienteService;

    public ObservableCollection<ClienteDto> Clientes { get; } = new();

    [ObservableProperty]
    private ClienteDto? clienteSeleccionado;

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

    [ObservableProperty]
    private decimal puntos;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand GuardarCommand { get; }
    public IAsyncRelayCommand EliminarCommand { get; }
    public IRelayCommand NuevoCommand { get; }

    public ClientesViewModel(IClienteService clienteService)
    {
        _clienteService = clienteService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync);
        NuevoCommand = new RelayCommand(Nuevo);
        _ = CargarAsync();
    }

    partial void OnClienteSeleccionadoChanged(ClienteDto? value)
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
        Puntos = value.PuntosFidelidad;
    }

    private async Task CargarAsync()
    {
        var resultado = await _clienteService.ObtenerTodosAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los clientes", resultado.Mensaje);
            return;
        }

        Clientes.Clear();
        foreach (var cliente in resultado.Datos!)
        {
            Clientes.Add(cliente);
        }
    }

    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MostrarError("Datos incompletos", "El nombre es obligatorio.");
            return;
        }

        var dto = new ClienteDto(
            ClienteSeleccionado?.Id ?? Guid.Empty,
            Nombre.Trim(),
            Documento,
            Telefono,
            Correo,
            Direccion,
            Puntos);

        var resultado = await _clienteService.GuardarAsync(dto);
        if (!resultado.Exitoso || resultado.Datos is null)
        {
            MostrarError("No fue posible guardar el cliente", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == resultado.Datos.Id);
    }

    private async Task EliminarAsync()
    {
        if (ClienteSeleccionado is null)
        {
            MostrarError("Seleccione un cliente", "Elija un cliente para eliminar.");
            return;
        }

        if (MessageBox.Show($"¿Eliminar al cliente {ClienteSeleccionado.Nombre}?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        var resultado = await _clienteService.EliminarAsync(ClienteSeleccionado.Id);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible eliminar el cliente", resultado.Mensaje);
            return;
        }

        await CargarAsync();
        Nuevo();
    }

    private void Nuevo()
    {
        ClienteSeleccionado = null;
        Nombre = string.Empty;
        Documento = null;
        Telefono = null;
        Correo = null;
        Direccion = null;
        Puntos = 0m;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
