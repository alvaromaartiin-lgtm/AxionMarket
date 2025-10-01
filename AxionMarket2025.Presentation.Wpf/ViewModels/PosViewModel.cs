using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Presentation.Wpf.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class PosViewModel : ViewModelBase
{
    private readonly IArticuloService _articuloService;
    private readonly IClienteService _clienteService;
    private readonly IEmpleadoService _empleadoService;
    private readonly IVentaService _ventaService;

    public ObservableCollection<ArticuloDto> Articulos { get; } = new();
    public ObservableCollection<ClienteDto> Clientes { get; } = new();
    public ObservableCollection<EmpleadoDto> Empleados { get; } = new();
    public ObservableCollection<PosLinea> Lineas { get; } = new();

    [ObservableProperty]
    private ArticuloDto? articuloSeleccionado;

    [ObservableProperty]
    private ClienteDto? clienteSeleccionado;

    [ObservableProperty]
    private EmpleadoDto? empleadoSeleccionado;

    [ObservableProperty]
    private decimal cantidad = 1m;

    [ObservableProperty]
    private decimal descuentoLinea;

    [ObservableProperty]
    private decimal totalVenta;

    [ObservableProperty]
    private decimal totalImpuestos;

    [ObservableProperty]
    private decimal totalDescuentos;

    [ObservableProperty]
    private decimal efectivoEntregado;

    public IAsyncRelayCommand CargarDatosCommand { get; }
    public IRelayCommand AgregarLineaCommand { get; }
    public IRelayCommand<PosLinea> QuitarLineaCommand { get; }
    public IAsyncRelayCommand ProcesarVentaCommand { get; }
    public IRelayCommand NuevoTicketCommand { get; }

    public PosViewModel(IArticuloService articuloService, IClienteService clienteService, IEmpleadoService empleadoService, IVentaService ventaService)
    {
        _articuloService = articuloService;
        _clienteService = clienteService;
        _empleadoService = empleadoService;
        _ventaService = ventaService;

        CargarDatosCommand = new AsyncRelayCommand(CargarDatosAsync);
        AgregarLineaCommand = new RelayCommand(AgregarLinea);
        QuitarLineaCommand = new RelayCommand<PosLinea>(QuitarLinea);
        ProcesarVentaCommand = new AsyncRelayCommand(ProcesarVentaAsync);
        NuevoTicketCommand = new RelayCommand(Limpiar);

        _ = CargarDatosAsync();
    }

    private async Task CargarDatosAsync()
    {
        await CargarArticulosAsync();
        await CargarClientesAsync();
        await CargarEmpleadosAsync();
    }

    private async Task CargarArticulosAsync()
    {
        var resultado = await _articuloService.ObtenerTodosAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los artículos", resultado.Mensaje);
            return;
        }

        Articulos.Clear();
        foreach (var articulo in resultado.Datos!)
        {
            Articulos.Add(articulo);
        }

        ArticuloSeleccionado = Articulos.FirstOrDefault();
    }

    private async Task CargarClientesAsync()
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

        ClienteSeleccionado = Clientes.FirstOrDefault();
    }

    private async Task CargarEmpleadosAsync()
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
            if (empleado.Activo)
            {
                Empleados.Add(empleado);
            }
        }

        EmpleadoSeleccionado = Empleados.FirstOrDefault();
    }

    private void AgregarLinea()
    {
        if (ArticuloSeleccionado is null)
        {
            MostrarError("Seleccione un artículo", "Elija un artículo para agregarlo al ticket.");
            return;
        }

        if (Cantidad <= 0)
        {
            MostrarError("Cantidad inválida", "La cantidad debe ser mayor que cero.");
            return;
        }

        var existente = Lineas.FirstOrDefault(l => l.Articulo.Id == ArticuloSeleccionado.Id);
        if (existente is null)
        {
            var nuevaLinea = new PosLinea(ArticuloSeleccionado, Cantidad) { Descuento = DescuentoLinea };
            Lineas.Add(nuevaLinea);
        }
        else
        {
            existente.Cantidad += Cantidad;
            existente.Descuento += DescuentoLinea;
        }

        RecalcularTotales();
        Cantidad = 1;
        DescuentoLinea = 0;
    }

    private void QuitarLinea(PosLinea? linea)
    {
        if (linea is null)
        {
            return;
        }

        Lineas.Remove(linea);
        RecalcularTotales();
    }

    private async Task ProcesarVentaAsync()
    {
        if (!Lineas.Any())
        {
            MostrarError("Ticket vacío", "Agregue al menos un artículo antes de cobrar.");
            return;
        }

        if (EmpleadoSeleccionado is null)
        {
            MostrarError("Seleccione un dependiente", "Debe seleccionar el dependiente que atiende la venta.");
            return;
        }

        var lineas = Lineas.Select(l => (l.Articulo.Id, l.Cantidad, l.Descuento)).ToList();
        var resultado = await _ventaService.ProcesarVentaAsync(
            EmpleadoSeleccionado.Id,
            ClienteSeleccionado?.Id,
            lineas,
            efectivoEntregado,
            generarFactura: ClienteSeleccionado is not null && !string.IsNullOrWhiteSpace(ClienteSeleccionado.DocumentoFiscal));

        if (!resultado.Exitoso || resultado.Datos is null)
        {
            MostrarError("No fue posible completar la venta", resultado.Mensaje);
            return;
        }

        MessageBox.Show($"Venta registrada correctamente. Ticket: {resultado.Datos.NumeroTicket}", "Venta exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
        Limpiar();
    }

    private void RecalcularTotales()
    {
        TotalVenta = Lineas.Sum(l => l.Total);
        TotalImpuestos = Lineas.Sum(l => l.Impuesto);
        TotalDescuentos = Lineas.Sum(l => l.Descuento);
    }

    private void Limpiar()
    {
        Lineas.Clear();
        RecalcularTotales();
        EfectivoEntregado = 0m;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
