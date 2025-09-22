using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AxionMarket.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ICashSessionService, CashSessionService>();
        services.AddScoped<IDocumentNumberService, DocumentNumberService>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IDatabaseMaintenanceService, DatabaseMaintenanceService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISupplierService, SupplierService>();
        return services;
    }
}
