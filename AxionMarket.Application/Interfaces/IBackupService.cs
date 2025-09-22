using AxionMarket.Application.Common;

namespace AxionMarket.Application.Interfaces;

public interface IBackupService
{
    Task<Result<string>> CreateBackupAsync(string destinationDirectory, CancellationToken cancellationToken = default);
    Task<Result> RestoreBackupAsync(string zipPath, CancellationToken cancellationToken = default);
}
