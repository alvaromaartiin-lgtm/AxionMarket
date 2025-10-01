using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Infrastructure.Extensions;
using AxionMarket2025.Infrastructure.Persistence;
using AxionMarket2025.Infrastructure.Persistence.Seed;
using AxionMarket2025.Presentation.Wpf.ViewModels;
using AxionMarket2025.Presentation.Wpf.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace AxionMarket2025.Presentation.Wpf;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"));

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "axionmarket.log"), rollingInterval: RollingInterval.Day)
            .CreateLogger();

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddInfrastructure(context.Configuration);

                services.AddSingleton<MainWindow>();
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<InicioViewModel>();
                services.AddSingleton<ArticulosViewModel>();
                services.AddSingleton<ClientesViewModel>();
                services.AddSingleton<ProveedoresViewModel>();
                services.AddSingleton<EmpleadosViewModel>();
                services.AddSingleton<PosViewModel>();
                services.AddSingleton<TicketsViewModel>();
                services.AddSingleton<CajaViewModel>();
                services.AddSingleton<ArqueosViewModel>();
                services.AddSingleton<AlmacenViewModel>();
                services.AddSingleton<ReportesViewModel>();
                services.AddSingleton<ConfiguracionViewModel>();
            })
            .UseSerilog()
            .Build();

        await _host.StartAsync();

        using (var scope = _host.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AxionMarketDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Seeder");
            await AxionMarketSeeder.SeedAsync(context, logger);
        }

        var splash = new SplashWindow();
        splash.Show();
        await Task.Delay(1800);
        splash.Close();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _host.Services.GetRequiredService<MainViewModel>();
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }

        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
