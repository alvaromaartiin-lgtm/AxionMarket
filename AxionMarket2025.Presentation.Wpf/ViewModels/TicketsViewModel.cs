using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket2025.Presentation.Wpf.ViewModels;

public partial class TicketsViewModel : ViewModelBase
{
    private readonly IReporteService _reporteService;

    public ObservableCollection<TicketDto> Tickets { get; } = new();

    [ObservableProperty]
    private DateTime? fechaInicio = DateTime.Today.AddDays(-7);

    [ObservableProperty]
    private DateTime? fechaFin = DateTime.Today;

    [ObservableProperty]
    private bool soloPendientes;

    public IAsyncRelayCommand CargarCommand { get; }

    public TicketsViewModel(IReporteService reporteService)
    {
        _reporteService = reporteService;
        CargarCommand = new AsyncRelayCommand(CargarAsync);
        _ = CargarAsync();
    }

    private async Task CargarAsync()
    {
        var resultado = await _reporteService.ListadoTicketsAsync(FechaInicio, FechaFin?.AddDays(1), SoloPendientes);
        if (!resultado.Exitoso)
        {
            MessageBox.Show(resultado.Mensaje, "Error al recuperar tickets", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Tickets.Clear();
        foreach (var ticket in resultado.Datos!)
        {
            Tickets.Add(ticket);
        }
    }
}
