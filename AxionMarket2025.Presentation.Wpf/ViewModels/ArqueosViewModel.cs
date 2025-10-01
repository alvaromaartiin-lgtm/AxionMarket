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

public partial class ArqueosViewModel : ViewModelBase
{
    private readonly ICajaService _cajaService;
    private readonly IEmpleadoService _empleadoService;

    public ObservableCollection<ConteoCajaDto> Conteos { get; } = new();
    public ObservableCollection<EmpleadoDto> Empleados { get; } = new();

    [ObservableProperty]
    private EmpleadoDto? empleadoSeleccionado;

    [ObservableProperty]
    private decimal efectivoInicial;

    [ObservableProperty]
    private decimal efectivoFinal;

    [ObservableProperty]
    private string? notas;

    [ObservableProperty]
    private DateTime? fechaInicio = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime? fechaFin = DateTime.Today;

    public IAsyncRelayCommand CargarCommand { get; }
    public IAsyncRelayCommand RegistrarCommand { get; }

    public ArqueosViewModel(ICajaService cajaService, IEmpleadoService empleadoService)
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
        var resultado = await _cajaService.ObtenerConteosAsync(FechaInicio, FechaFin?.AddDays(1));
        if (!resultado.Exitoso)
        {
            MostrarError("No se pudieron cargar los arqueos", resultado.Mensaje);
            return;
        }

        Conteos.Clear();
        foreach (var conteo in resultado.Datos!)
        {
            Conteos.Add(conteo);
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
            MostrarError("Seleccione un dependiente", "Seleccione quién registra el arqueo.");
            return;
        }

        var resultado = await _cajaService.RegistrarConteoAsync(EmpleadoSeleccionado.Id, EfectivoInicial, EfectivoFinal, Notas);
        if (!resultado.Exitoso)
        {
            MostrarError("No fue posible registrar el arqueo", resultado.Mensaje);
            return;
        }

        Conteos.Insert(0, resultado.Datos!);
        EfectivoInicial = 0;
        EfectivoFinal = 0;
        Notas = string.Empty;
    }

    private static void MostrarError(string titulo, string mensaje)
    {
        MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
