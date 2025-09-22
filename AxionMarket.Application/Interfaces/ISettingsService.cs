using AxionMarket.Application.Common;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ISettingsService
{
    Task<Result<CompanyProfile>> GetCompanyProfileAsync(CancellationToken cancellationToken = default);
    Task<Result<CompanyProfile>> UpdateCompanyProfileAsync(CompanyProfile profile, CancellationToken cancellationToken = default);
    Task<Result> SetSettingAsync(string key, object value, CancellationToken cancellationToken = default);
    Task<Result<T?>> GetSettingAsync<T>(string key, CancellationToken cancellationToken = default);
}
