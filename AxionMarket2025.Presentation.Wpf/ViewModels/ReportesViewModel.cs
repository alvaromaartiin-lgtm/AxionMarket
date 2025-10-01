using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class ReportesViewModel : ViewModelBase
{
    private readonly IReporteService _reporteService;

    public ObservableCollection<VentaDto> Ventas { get; } = new();
    public ObservableCollection<MovimientoCajaDto> MovimientosCaja { get; } = new();
    public ObservableCollection<MovimientoAlmacenDto> MovimientosAlmacen { get; } = new();
    public ObservableCollection<FacturaDto> Facturas { get; } = new();
    public ObservableCollection<string> Accesos { get; } = new();

    [ObservableProperty]
    private DateTime? fechaInicio = new DateTime(DateTime.Today.Year, 1, 1);

    [ObservableProperty]
    private DateTime? fechaFin = DateTime.Today;

    [ObservableProperty]
    private ResumenAnualDto? resumenActual;

    [ObservableProperty]
    private decimal facturacionGlobal;

    [ObservableProperty]
    private decimal impuestosAnuales;

    [ObservableProperty]
    private decimal beneficioAnual;

    public IAsyncRelayCommand CargarVentasCommand { get; }
    public IAsyncRelayCommand CargarCajaCommand { get; }
    public IAsyncRelayCommand CargarAlmacenCommand { get; }
    public IAsyncRelayCommand CargarFacturasCommand { get; }
    public IAsyncRelayCommand CargarResumenCommand { get; }
    public IAsyncRelayCommand CargarAccesosCommand { get; }

    public ReportesViewModel(IReporteService reporteService)
    {
        _reporteService = reporteService;
        CargarVentasCommand = new AsyncRelayCommand(CargarVentasAsync);
        CargarCajaCommand = new AsyncRelayCommand(CargarCajaAsync);
        CargarAlmacenCommand = new AsyncRelayCommand(CargarAlmacenAsync);
        CargarFacturasCommand = new AsyncRelayCommand(CargarFacturasAsync);
        CargarResumenCommand = new AsyncRelayCommand(CargarResumenAsync);
        CargarAccesosCommand = new AsyncRelayCommand(CargarAccesosAsync);
        _ = CargarResumenAsync();
    }

    private async Task CargarVentasAsync()
    {
        var resultado = await _reporteService.ListadoVentasAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar las ventas", resultado.Mensaje);
            return;
        }

        Ventas.Clear();
        foreach (var venta in resultado.Datos!)
        {
            Ventas.Add(venta);
        }
    }

    private async Task CargarCajaAsync()
    {
        var resultado = await _reporteService.ListadoMovimientosCajaAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los movimientos de caja", resultado.Mensaje);
            return;
        }

        MovimientosCaja.Clear();
        foreach (var movimiento in resultado.Datos!)
        {
            MovimientosCaja.Add(movimiento);
        }
    }

    private async Task CargarAlmacenAsync()
    {
        var resultado = await _reporteService.ListadoAlmacenAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los movimientos de almacén", resultado.Mensaje);
            return;
        }

        MovimientosAlmacen.Clear();
        foreach (var movimiento in resultado.Datos!)
        {
            MovimientosAlmacen.Add(movimiento);
        }
    }

    private async Task CargarFacturasAsync()
    {
        var resultado = await _reporteService.ListadoFacturasAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar las facturas", resultado.Mensaje);
            return;
        }

        Facturas.Clear();
        foreach (var factura in resultado.Datos!)
        {
            Facturas.Add(factura);
        }
    }

    private async Task CargarResumenAsync()
    {
        var anio = DateTime.Today.Year;
        var resumen = await _reporteService.ObtenerResumenAnualAsync(anio);
        if (!resumen.Exitoso)
        {
            MostrarError("No se pudo calcular el resumen anual", resumen.Mensaje);
            return;
        }

        ResumenActual = resumen.Datos;

        var facturacion = await _reporteService.ObtenerFacturacionGlobalAsync(anio);
        if (facturacion.Exitoso)
        {
            FacturacionGlobal = facturacion.Datos;
        }

        var impuestos = await _reporteService.ObtenerTotalImpuestosAsync(anio);
        if (impuestos.Exitoso)
        {
            ImpuestosAnuales = impuestos.Datos;
        }

        var beneficio = await _reporteService.ObtenerBeneficioTotalAsync(anio);
        if (beneficio.Exitoso)
        {
            BeneficioAnual = beneficio.Datos;
        }
    }

    private async Task CargarAccesosAsync()
    {
        var resultado = await _reporteService.ListadoAccesosAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudo cargar el registro de accesos", resultado.Mensaje);
            return;
        }

        Accesos.Clear();
        foreach (var acceso in resultado.Datos!)
        {
            Accesos.Add(acceso);
        }
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
