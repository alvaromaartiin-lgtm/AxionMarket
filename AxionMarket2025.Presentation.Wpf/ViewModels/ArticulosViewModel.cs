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

public partial class ArticulosViewModel : ViewModelBase
{
    private readonly IArticuloService _articuloService;

    public ObservableCollection<ArticuloDto> Articulos { get; } = new();
    public ObservableCollection<FamiliaArticuloDto> Familias { get; } = new();

    [ObservableProperty]
    private ArticuloDto? articuloSeleccionado;

    [ObservableProperty]
    private string codigo = string.Empty;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string? descripcion;

    [ObservableProperty]
    private decimal precioVenta;

    [ObservableProperty]
    private decimal precioCosto;

    [ObservableProperty]
    private decimal impuesto;

    [ObservableProperty]
    private decimal existencias;

    [ObservableProperty]
    private string? codigoBarras;

    [ObservableProperty]
    private FamiliaArticuloDto? familiaSeleccionada;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand GuardarCommand { get; }
    public IAsyncRelayCommand EliminarCommand { get; }
    public IAsyncRelayCommand AjustarExistenciasCommand { get; }
    public IRelayCommand NuevoCommand { get; }
    public IAsyncRelayCommand BuscarCommand { get; }

    public ArticulosViewModel(IArticuloService articuloService)
    {
        _articuloService = articuloService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        GuardarCommand = new AsyncRelayCommand(GuardarAsync);
        EliminarCommand = new AsyncRelayCommand(EliminarAsync);
        AjustarExistenciasCommand = new AsyncRelayCommand(AjustarExistenciasAsync);
        NuevoCommand = new RelayCommand(Nuevo);
        BuscarCommand = new AsyncRelayCommand(BuscarAsync);
        _ = CargarAsync();
    }

    partial void OnArticuloSeleccionadoChanged(ArticuloDto? value)
    {
        if (value is null)
        {
            return;
        }

        Codigo = value.Codigo;
        Nombre = value.Nombre;
        Descripcion = value.Descripcion;
        PrecioVenta = value.PrecioVenta;
        PrecioCosto = value.PrecioCosto;
        Impuesto = value.Impuesto;
        Existencias = value.Existencias;
        CodigoBarras = value.CodigoBarras;
        Activo = value.Activo;
        FamiliaSeleccionada = Familias.FirstOrDefault(f => f.Id == value.FamiliaId);
    }

    private async Task CargarAsync()
    {
        await CargarFamiliasAsync();
        await BuscarAsync();
    }

    private async Task CargarFamiliasAsync()
    {
        var resultado = await _articuloService.ObtenerFamiliasAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("Error al cargar familias", resultado.Mensaje);
            return;
        }

        Familias.Clear();
        foreach (var familia in resultado.Datos!)
        {
            Familias.Add(familia);
        }
    }

    private async Task BuscarAsync()
    {
        var resultado = string.IsNullOrWhiteSpace(TextoBusqueda)
            ? await _articuloService.ObtenerTodosAsync()
            : await _articuloService.BuscarAsync(TextoBusqueda);

        if (!resultado.Exitoso)
        {
            MostrarError("No se pudo obtener la lista de artículos", resultado.Mensaje);
            return;
        }

        Articulos.Clear();
        foreach (var articulo in resultado.Datos!)
        {
            Articulos.Add(articulo);
        }
    }

    private async Task GuardarAsync()
    {
        if (FamiliaSeleccionada is null)
        {
            MostrarError("Datos incompletos", "Seleccione una familia de artículos.");
            return;
        }

        var dto = new ArticuloDto(
            ArticuloSeleccionado?.Id ?? Guid.Empty,
            Codigo.Trim(),
            Nombre.Trim(),
            Descripcion,
            PrecioVenta,
            PrecioCosto,
            Impuesto,
            Existencias,
            CodigoBarras,
            FamiliaSeleccionada.Id,
            FamiliaSeleccionada.Nombre,
            Activo);

        var resultado = ArticuloSeleccionado is null
            ? await _articuloService.CrearAsync(dto)
            : await _articuloService.ActualizarAsync(dto);

        if (!resultado.Exitoso || resultado.Datos is null)
        {
            MostrarError("No fue posible guardar el artículo", resultado.Mensaje);
            return;
        }

        await BuscarAsync();
        ArticuloSeleccionado = Articulos.FirstOrDefault(a => a.Id == resultado.Datos.Id);
    }

    private async Task EliminarAsync()
    {
        if (ArticuloSeleccionado is null)
        {
            MostrarError("Seleccione un artículo", "Debe escoger un artículo antes de eliminar.");
            return;
        }

        if (MessageBox.Show($"¿Desea eliminar el artículo {ArticuloSeleccionado.Nombre}?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        var resultado = await _articuloService.EliminarAsync(ArticuloSeleccionado.Id);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible eliminar el artículo", resultado.Mensaje);
            return;
        }

        await BuscarAsync();
        Nuevo();
    }

    private async Task AjustarExistenciasAsync()
    {
        if (ArticuloSeleccionado is null)
        {
            MostrarError("Seleccione un artículo", "Debe escoger un artículo para ajustar existencias.");
            return;
        }

        var diferencia = Existencias - ArticuloSeleccionado.Existencias;
        if (Math.Abs(diferencia) < 0.0001m)
        {
            return;
        }

        var resultado = await _articuloService.AjustarInventarioAsync(ArticuloSeleccionado.Id, diferencia, "Ajuste manual desde interfaz");
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudo ajustar el inventario", resultado.Mensaje);
            return;
        }

        await BuscarAsync();
    }

    private void Nuevo()
    {
        ArticuloSeleccionado = null;
        Codigo = string.Empty;
        Nombre = string.Empty;
        Descripcion = null;
        PrecioVenta = 0m;
        PrecioCosto = 0m;
        Impuesto = 21m;
        Existencias = 0m;
        CodigoBarras = null;
        FamiliaSeleccionada = Familias.FirstOrDefault();
        Activo = true;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
