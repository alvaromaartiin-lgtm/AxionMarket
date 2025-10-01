using System;
using System.Linq;
using System.Threading.Tasks;
    using AxionMarket2025.Domain.Entities;
    using AxionMarket2025.Domain.Enums;
    using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AxionMarket2025.Infrastructure.Persistence.Seed;

public static class AxionMarketSeeder
{
    public static async Task SeedAsync(AxionMarketDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (!context.Familias.Any())
        {
            var alimentos = new FamiliaArticulo { Nombre = "Alimentos", Descripcion = "Productos alimenticios" };
            var limpieza = new FamiliaArticulo { Nombre = "Limpieza", Descripcion = "Hogar y limpieza" };
            context.Familias.AddRange(alimentos, limpieza);

            context.Articulos.AddRange(
                new Articulo { Codigo = "A001", Nombre = "Leche entera 1L", Familia = alimentos, PrecioVenta = 1.20m, PrecioCosto = 0.80m, Impuesto = 10m, Existencias = 50 },
                new Articulo { Codigo = "A002", Nombre = "Pan integral", Familia = alimentos, PrecioVenta = 1.00m, PrecioCosto = 0.60m, Impuesto = 10m, Existencias = 30 },
                new Articulo { Codigo = "L001", Nombre = "Detergente líquido", Familia = limpieza, PrecioVenta = 3.50m, PrecioCosto = 2.00m, Impuesto = 21m, Existencias = 20 }
            );
        }

        if (!context.Empleados.Any())
        {
            context.Empleados.AddRange(
                new Empleado { Nombre = "Laura Martínez", Cargo = "Cajera", CorreoElectronico = "laura@axionmarket.com", Telefono = "600123456" },
                new Empleado { Nombre = "Carlos Pérez", Cargo = "Supervisor", CorreoElectronico = "carlos@axionmarket.com", Telefono = "600654321" }
            );
        }

        if (!context.Clientes.Any())
        {
            context.Clientes.AddRange(
                new Cliente { Nombre = "Cliente contado" },
                new Cliente { Nombre = "María Gómez", CorreoElectronico = "maria@example.com", Telefono = "611222333", DocumentoFiscal = "12345678A" }
            );
        }

        if (!context.Proveedores.Any())
        {
            context.Proveedores.AddRange(
                new Proveedor { Nombre = "Distribuciones Atlántico", CorreoElectronico = "ventas@atlantico.com", Telefono = "955123987" },
                new Proveedor { Nombre = "LimpiaMax", CorreoElectronico = "contacto@limpimax.com" }
            );
        }

        if (!context.Configuraciones.Any())
        {
            context.Configuraciones.AddRange(
                new ConfiguracionSistema { Clave = "NombreEmpresa", Valor = "Axion Market 2025", Descripcion = "Nombre mostrado en el sistema", Protegido = true },
                new ConfiguracionSistema { Clave = "IVA_PorDefecto", Valor = "21", Descripcion = "Porcentaje de IVA por defecto", Protegido = false }
            );
        }

        if (!context.Dispositivos.Any())
        {
            context.Dispositivos.AddRange(
                new ConfiguracionDispositivo { Tipo = TipoDispositivo.ImpresoraTicket, Nombre = "Epson TM-T20", Puerto = "USB1", Habilitado = true },
                new ConfiguracionDispositivo { Tipo = TipoDispositivo.CajonPortamonedas, Nombre = "Caja estándar", Puerto = "COM1", Habilitado = true }
            );
        }

        if (!context.RegistrosAcceso.Any())
        {
            context.RegistrosAcceso.Add(new RegistroAcceso { Usuario = "Sistema", Accion = "Inicialización", Detalles = "Datos de ejemplo" });
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Datos de ejemplo cargados correctamente.");
    }
}
