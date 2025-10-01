using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Domain.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class CajaViewModel : ViewModelBase
{
    private readonly ICajaService _cajaService;
    private readonly IEmpleadoService _empleadoService;

    public ObservableCollection<MovimientoCajaDto> Movimientos { get; } = new();
    public ObservableCollection<EmpleadoDto> Empleados { get; } = new();

    [ObservableProperty]
    private EmpleadoDto? empleadoSeleccionado;

    [ObservableProperty]
    private decimal importe;

    [ObservableProperty]
    private string concepto = string.Empty;

    [ObservableProperty]
    private string tipoMovimiento = TipoMovimientoCaja.Ingreso.ToString();

    [ObservableProperty]
    private DateTime? fechaInicio = DateTime.Today.AddDays(-7);

    [ObservableProperty]
    private DateTime? fechaFin = DateTime.Today;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand RegistrarCommand { get; }

    public CajaViewModel(ICajaService cajaService, IEmpleadoService empleadoService)
    {
        _cajaService = cajaService;
        _empleadoService = empleadoService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        RegistrarCommand = new AsyncRelayCommand(RegistrarAsync);
        _ = CargarAsync();
    }

    private async Task CargarAsync()
    {
        await CargarEmpleadosAsync();
        var movimientos = await _cajaService.ObtenerMovimientosAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!movimientos.Exitoso)
        {
            MostrarError("No se pudieron cargar los movimientos", movimientos.Mensaje);
            return;
        }

        Movimientos.Clear();
        foreach (var movimiento in movimientos.Datos!)
        {
            Movimientos.Add(movimiento);
        }
    }

    private async Task CargarEmpleadosAsync()
    {
        if (Empleados.Any())
        {
            return;
        }

        var resultado = await _empleadoService.ObtenerTodosAsync();
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los dependientes", resultado.Mensaje);
            return;
        }

        foreach (var empleado in resultado.Datos!)
        {
            if (empleado.Activo)
            {
                Empleados.Add(empleado);
            }
        }

        EmpleadoSeleccionado = Empleados.FirstOrDefault();
    }

    private async Task RegistrarAsync()
    {
        if (EmpleadoSeleccionado is null)
        {
            MostrarError("Seleccione un dependiente", "Debe seleccionar quién realiza el movimiento.");
            return;
        }

        if (importe == 0)
        {
            MostrarError("Importe inválido", "Indique un importe distinto de cero.");
            return;
        }

        var resultado = await _cajaService.RegistrarMovimientoAsync(EmpleadoSeleccionado.Id, Importe, Concepto, TipoMovimiento);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible registrar el movimiento", resultado.Mensaje);
            return;
        }

        Movimientos.Insert(0, resultado.Datos!);
        Importe = 0m;
        Concepto = string.Empty;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
