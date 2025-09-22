using System;
using System.Threading;
using System.Threading.Tasks;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AxionMarket.Presentation.Wpf.ViewModels;

public partial class CashViewModel : ObservableObject
{
    private readonly ICashSessionService _cashSessionService;

    [ObservableProperty]
    private decimal openingAmount;

    [ObservableProperty]
    private decimal closingAmount;

    [ObservableProperty]
    private decimal movementAmount;

    [ObservableProperty]
    private string movementDescription = string.Empty;

    [ObservableProperty]
    private CashSummaryDto? summary;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public IAsyncRelayCommand OpenSessionCommand { get; }
    public IAsyncRelayCommand CloseSessionCommand { get; }
    public IAsyncRelayCommand CashInCommand { get; }
    public IAsyncRelayCommand CashOutCommand { get; }
    public IAsyncRelayCommand LoadSummaryCommand { get; }

    public CashViewModel(ICashSessionService cashSessionService)
    {
        _cashSessionService = cashSessionService;
        OpenSessionCommand = new AsyncRelayCommand(OpenSessionAsync);
        CloseSessionCommand = new AsyncRelayCommand(CloseSessionAsync);
        CashInCommand = new AsyncRelayCommand(RegisterCashInAsync);
        CashOutCommand = new AsyncRelayCommand(RegisterCashOutAsync);
        LoadSummaryCommand = new AsyncRelayCommand(LoadSummaryAsync);
    }

    private async Task OpenSessionAsync()
    {
        var result = await _cashSessionService.OpenSessionAsync(Guid.Empty, OpeningAmount, CancellationToken.None);
        StatusMessage = result.Message;
    }

    private async Task CloseSessionAsync()
    {
        var sessionResult = await _cashSessionService.GetActiveSessionAsync(Guid.Empty, CancellationToken.None);
        if (!sessionResult.Succeeded || sessionResult.Value is null)
        {
            StatusMessage = sessionResult.Message;
            return;
        }

        var result = await _cashSessionService.CloseSessionAsync(sessionResult.Value.Id, Guid.Empty, ClosingAmount, CancellationToken.None);
        StatusMessage = result.Message;
    }

    private async Task RegisterCashInAsync()
    {
        await RegisterMovementAsync(CashMovementType.CashIn);
    }

    private async Task RegisterCashOutAsync()
    {
        await RegisterMovementAsync(CashMovementType.CashOut);
    }

    private async Task RegisterMovementAsync(CashMovementType type)
    {
        var sessionResult = await _cashSessionService.GetActiveSessionAsync(Guid.Empty, CancellationToken.None);
        if (!sessionResult.Succeeded || sessionResult.Value is null)
        {
            StatusMessage = sessionResult.Message;
            return;
        }

        var result = await _cashSessionService.RegisterMovementAsync(sessionResult.Value.Id, Guid.Empty, type == CashMovementType.CashOut ? -Math.Abs(MovementAmount) : Math.Abs(MovementAmount), MovementDescription, type, CancellationToken.None);
        StatusMessage = result.Message;
    }

    private async Task LoadSummaryAsync()
    {
        var result = await _cashSessionService.GetDailySummaryAsync(DateTime.Today, CancellationToken.None);
        if (!result.Succeeded || result.Value is null)
        {
            StatusMessage = result.Message;
            return;
        }

        Summary = result.Value;
        StatusMessage = Properties.Resources.CashSummaryLoaded;
    }
}
