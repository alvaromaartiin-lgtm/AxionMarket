using System.Collections.Generic;
using System.Collections.ObjectModel;
using AxionMarket2025.Presentation.Wpf.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IDictionary<string, ViewModelBase> _vistas;

    [ObservableProperty]
    private ViewModelBase _vistaActual;

    [ObservableProperty]
    private string _tituloSeccion = "Inicio";

    public ObservableCollection<NavigationItem> OpcionesMenu { get; }

    public IRelayCommand<string> CambiarVistaCommand { get; }

    public MainViewModel(
        InicioViewModel inicio,
        ArticulosViewModel articulos,
        ClientesViewModel clientes,
        ProveedoresViewModel proveedores,
        EmpleadosViewModel empleados,
        PosViewModel pos,
        TicketsViewModel tickets,
        CajaViewModel caja,
        ArqueosViewModel arqueos,
        AlmacenViewModel almacen,
        ReportesViewModel reportes,
        ConfiguracionViewModel configuracion)
    {
        _vistas = new Dictionary<string, ViewModelBase>
        {
            ["Inicio"] = inicio,
            ["Articulos"] = articulos,
            ["Familias"] = articulos,
            ["Clientes"] = clientes,
            ["Proveedores"] = proveedores,
            ["Empleados"] = empleados,
            ["POS"] = pos,
            ["TicketsEmitidos"] = tickets,
            ["TicketsPendientes"] = tickets,
            ["MovimientosCaja"] = caja,
            ["ArqueoCaja"] = arqueos,
            ["EntradasAlmacen"] = almacen,
            ["MovimientosAlmacen"] = almacen,
            ["Reportes"] = reportes,
            ["Configuracion"] = configuracion
        };

        OpcionesMenu = new ObservableCollection<NavigationItem>
        {
            new("Artículos", "Archivo", "Articulos"),
            new("Familias de artículos", "Archivo", "Familias"),
            new("Dependientes", "Archivo", "Empleados"),
            new("Clientes", "Archivo", "Clientes"),
            new("Proveedores", "Archivo", "Proveedores"),
            new("Terminal Punto de Venta", "Caja", "POS"),
            new("Tickets emitidos", "Caja", "TicketsEmitidos"),
            new("Tickets pendientes", "Caja", "TicketsPendientes"),
            new("Movimientos de caja", "Caja", "MovimientosCaja"),
            new("Arqueo de caja", "Caja", "ArqueoCaja"),
            new("Entradas de mercancía", "Almacén", "EntradasAlmacen"),
            new("Movimientos de almacén", "Almacén", "MovimientosAlmacen"),
            new("Listados y estadísticas", "Listados", "Reportes"),
            new("Configuración general", "Utilidades", "Configuracion")
        };

        CambiarVistaCommand = new RelayCommand<string>(CambiarVista);
        _vistaActual = inicio;
    }

    private void CambiarVista(string? clave)
    {
        if (string.IsNullOrWhiteSpace(clave))
        {
            return;
        }

        if (_vistas.TryGetValue(clave, out var vm))
        {
            VistaActual = vm;
            TituloSeccion = ObtenerTitulo(clave);
        }
    }

    private string ObtenerTitulo(string clave) => clave switch
    {
        "Articulos" => "Artículos",
        "Familias" => "Familias de artículos",
        "Clientes" => "Clientes",
        "Proveedores" => "Proveedores",
        "Empleados" => "Dependientes",
        "POS" => "Terminal punto de venta",
        "TicketsEmitidos" => "Tickets emitidos",
        "TicketsPendientes" => "Tickets pendientes",
        "MovimientosCaja" => "Movimientos de caja",
        "ArqueoCaja" => "Arqueo de caja",
        "EntradasAlmacen" => "Entradas de mercancía",
        "MovimientosAlmacen" => "Movimientos de almacén",
        "Reportes" => "Listados y reportes",
        "Configuracion" => "Configuración del sistema",
        _ => "Inicio"
    };
}
