using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class AlmacenViewModel : ViewModelBase
{
    private readonly IAlmacenService _almacenService;
    private readonly IArticuloService _articuloService;
    private readonly IProveedorService _proveedorService;

    public ObservableCollection<MovimientoAlmacenDto> Movimientos { get; } = new();
    public ObservableCollection<ArticuloDto> Articulos { get; } = new();
    public ObservableCollection<ProveedorDto> Proveedores { get; } = new();

    public ObservableCollection<LineaEntrada> LineasEntrada { get; } = new();

    [ObservableProperty]
    private DateTime? fechaInicio = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime? fechaFin = DateTime.Today;

    [ObservableProperty]
    private ArticuloDto? articuloSeleccionado;

    [ObservableProperty]
    private ProveedorDto? proveedorSeleccionado;

    [ObservableProperty]
    private decimal cantidad = 1;

    [ObservableProperty]
    private decimal costoUnitario;

    [ObservableProperty]
    private string referencia = string.Empty;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand RegistrarEntradaCommand { get; }
    public IRelayCommand AgregarLineaEntradaCommand { get; }
    public IRelayCommand<LineaEntrada> QuitarLineaEntradaCommand { get; }

    public AlmacenViewModel(IAlmacenService almacenService, IArticuloService articuloService, IProveedorService proveedorService)
    {
        _almacenService = almacenService;
        _articuloService = articuloService;
        _proveedorService = proveedorService;

        CargarCommand = new AsyncRelayCommand(CargarAsync);
        RegistrarEntradaCommand = new AsyncRelayCommand(RegistrarEntradaAsync);
        AgregarLineaEntradaCommand = new RelayCommand(AgregarLineaEntrada);
        QuitarLineaEntradaCommand = new RelayCommand<LineaEntrada>(QuitarLineaEntrada);

        _ = CargarAsync();
    }

    private async Task CargarAsync()
    {
        await CargarArticulosAsync();
        await CargarProveedoresAsync();
        await CargarMovimientosAsync();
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

    private async Task CargarProveedoresAsync()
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

        ProveedorSeleccionado = Proveedores.FirstOrDefault();
    }

    private async Task CargarMovimientosAsync()
    {
        var resultado = await _almacenService.ObtenerMovimientosAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los movimientos", resultado.Mensaje);
            return;
        }

        Movimientos.Clear();
        foreach (var movimiento in resultado.Datos!)
        {
            Movimientos.Add(movimiento);
        }
    }

    private void AgregarLineaEntrada()
    {
        if (ArticuloSeleccionado is null)
        {
            MostrarError("Seleccione un artículo", "Debe indicar un artículo para agregar la línea.");
            return;
        }

        if (Cantidad <= 0)
        {
            MostrarError("Cantidad inválida", "La cantidad debe ser mayor que cero.");
            return;
        }

        LineasEntrada.Add(new LineaEntrada(ArticuloSeleccionado, Cantidad, costoUnitario));
        Cantidad = 1;
        CostoUnitario = ArticuloSeleccionado.PrecioCosto;
    }

    private void QuitarLineaEntrada(LineaEntrada? linea)
    {
        if (linea is null)
        {
            return;
        }

        LineasEntrada.Remove(linea);
    }

    private async Task RegistrarEntradaAsync()
    {
        if (ProveedorSeleccionado is null)
        {
            MostrarError("Seleccione un proveedor", "Debe elegir un proveedor para registrar la entrada.");
            return;
        }

        if (!LineasEntrada.Any())
        {
            MostrarError("Sin líneas", "Agregue artículos a la entrada antes de guardar.");
            return;
        }

        var lineas = LineasEntrada.Select(l => (l.Articulo.Id, l.Cantidad, l.Costo)).ToList();
        var resultado = await _almacenService.RegistrarEntradaAsync(ProveedorSeleccionado.Id, lineas, Referencia);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible registrar la entrada", resultado.Mensaje);
            return;
        }

        LineasEntrada.Clear();
        Referencia = string.Empty;
        await CargarMovimientosAsync();
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    public class LineaEntrada
    {
        public LineaEntrada(ArticuloDto articulo, decimal cantidad, decimal costo)
        {
            Articulo = articulo;
            Cantidad = cantidad;
            Costo = costo;
        }

        public ArticuloDto Articulo { get; }
        public decimal Cantidad { get; }
        public decimal Costo { get; }
        public decimal Total => Cantidad * Costo;
    }
}
