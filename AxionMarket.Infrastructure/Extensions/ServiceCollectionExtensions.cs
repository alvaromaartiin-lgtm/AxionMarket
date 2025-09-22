using System;
using System.IO;
using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Infrastructure.Persistence;
using AxionMarket.Infrastructure.Printing;
using AxionMarket.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AxionMarket.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var dataRoot = configuration.GetValue<string>("DataRoot") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AxionMarket");
        Directory.CreateDirectory(dataRoot);

        var dataPaths = new DataPaths
        {
            DatabasePath = Path.Combine(dataRoot, "AxionMarket.db"),
            DocumentsPath = Path.Combine(dataRoot, "Documentos"),
            BackupsPath = Path.Combine(dataRoot, "Respaldos"),
            LogsPath = Path.Combine(dataRoot, "Logs")
        };

        configuration.GetSection("DataPaths").Bind(dataPaths);

        Directory.CreateDirectory(Path.GetDirectoryName(dataPaths.DatabasePath)!);
        Directory.CreateDirectory(dataPaths.DocumentsPath);
        Directory.CreateDirectory(dataPaths.BackupsPath);
        Directory.CreateDirectory(dataPaths.LogsPath);

        services.Configure<DataPaths>(options =>
        {
            options.DatabasePath = dataPaths.DatabasePath;
            options.DocumentsPath = dataPaths.DocumentsPath;
            options.BackupsPath = dataPaths.BackupsPath;
            options.LogsPath = dataPaths.LogsPath;
        });

        var provider = configuration.GetValue<string>("Database:Provider") ?? "Sqlite";
        if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = configuration.GetConnectionString("SqlServer") ?? throw new InvalidOperationException("Connection string SqlServer no configurada");
            services.AddDbContext<AxionMarketDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(AxionMarketDbContext).Assembly.FullName));
            });
        }
        else
        {
            var connectionString = configuration.GetConnectionString("Sqlite");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = $"Data Source={dataPaths.DatabasePath}";
            }

            services.AddDbContext<AxionMarketDbContext>(options =>
            {
                options.UseSqlite(connectionString, sqlite => sqlite.MigrationsAssembly(typeof(AxionMarketDbContext).Assembly.FullName));
            });
        }

        services.AddScoped<IAxionMarketDbContext>(sp => sp.GetRequiredService<AxionMarketDbContext>());
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<ITicketPrinter, EscPosTicketPrinter>();
        services.AddSingleton<IInvoiceExporter, PdfInvoiceExporter>();

        return services;
    }
}
