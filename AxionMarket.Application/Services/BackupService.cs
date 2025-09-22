using System.IO.Compression;
using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace AxionMarket.Application.Services;

public class BackupService : IBackupService
{
    private readonly DataPaths _paths;

    public BackupService(IOptions<DataPaths> options)
    {
        _paths = options.Value;
    }

    public async Task<Result<string>> CreateBackupAsync(string destinationDirectory, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(destinationDirectory);
        Directory.CreateDirectory(_paths.DocumentsPath);

        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var backupPath = Path.Combine(destinationDirectory, $"AxionMarket_{timestamp}.zip");

        await using var zipStream = new FileStream(backupPath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create);

        if (File.Exists(_paths.DatabasePath))
        {
            archive.CreateEntryFromFile(_paths.DatabasePath, Path.GetFileName(_paths.DatabasePath));
        }

        if (Directory.Exists(_paths.DocumentsPath))
        {
            foreach (var file in Directory.GetFiles(_paths.DocumentsPath, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(_paths.DocumentsPath, file);
                archive.CreateEntryFromFile(file, Path.Combine("Documentos", relative).Replace('\\', '/'));
            }
        }

        return Result<string>.Success(backupPath, "Copia de seguridad creada");
    }

    public async Task<Result> RestoreBackupAsync(string zipPath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(zipPath))
        {
            return Result.Failure("Archivo de respaldo no encontrado");
        }

        using var archive = ZipFile.OpenRead(zipPath);
        var tempDirectory = Path.Combine(Path.GetTempPath(), "AxionMarketRestore", Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDirectory);

        foreach (var entry in archive.Entries)
        {
            var targetPath = Path.Combine(tempDirectory, entry.FullName);
            var targetDir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            if (string.IsNullOrEmpty(entry.Name))
            {
                continue;
            }

            await using var entryStream = entry.Open();
            await using var fileStream = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
            await entryStream.CopyToAsync(fileStream, cancellationToken);
        }

        var dbFile = Directory.GetFiles(tempDirectory, "*.db", SearchOption.TopDirectoryOnly).FirstOrDefault();
        if (dbFile is not null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_paths.DatabasePath)!);
            File.Copy(dbFile, _paths.DatabasePath, overwrite: true);
        }

        var documentsSource = Path.Combine(tempDirectory, "Documentos");
        if (Directory.Exists(documentsSource))
        {
            Directory.CreateDirectory(_paths.DocumentsPath);
            foreach (var file in Directory.GetFiles(documentsSource, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(documentsSource, file);
                var destinationFile = Path.Combine(_paths.DocumentsPath, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);
                File.Copy(file, destinationFile, overwrite: true);
            }
        }

        Directory.Delete(tempDirectory, recursive: true);
        return Result.Success("Respaldo restaurado");
    }
}
