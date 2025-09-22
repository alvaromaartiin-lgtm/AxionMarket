using System.Text.Json;
using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class SettingsService : ISettingsService
{
    private readonly IAxionMarketDbContext _context;

    public SettingsService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CompanyProfile>> GetCompanyProfileAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _context.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            profile = new CompanyProfile
            {
                Name = "Axion Market",
                TaxId = "00000000A",
                Address = "",
                DefaultCurrency = "EUR",
                DefaultVatRate = 21m
            };
            _context.CompanyProfiles.Add(profile);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result<CompanyProfile>.Success(profile);
    }

    public async Task<Result<CompanyProfile>> UpdateCompanyProfileAsync(CompanyProfile profile, CancellationToken cancellationToken = default)
    {
        var existing = await _context.CompanyProfiles.FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            _context.CompanyProfiles.Add(profile);
        }
        else
        {
            existing.Name = profile.Name;
            existing.TaxId = profile.TaxId;
            existing.Address = profile.Address;
            existing.DefaultCurrency = profile.DefaultCurrency;
            existing.DefaultVatRate = profile.DefaultVatRate;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<CompanyProfile>.Success(profile, "Datos actualizados");
    }

    public async Task<Result> SetSettingAsync(string key, object value, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(value);
        var existing = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key, cancellationToken);
        if (existing is null)
        {
            existing = new Setting { Key = key, ValueJson = json };
            _context.Settings.Add(existing);
        }
        else
        {
            existing.ValueJson = json;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<T?>> GetSettingAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var setting = await _context.Settings.FirstOrDefaultAsync(s => s.Key == key, cancellationToken);
        if (setting is null)
        {
            return Result<T?>.Success(default);
        }

        var value = JsonSerializer.Deserialize<T>(setting.ValueJson);
        return Result<T?>.Success(value);
    }
}
