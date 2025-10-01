using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.DTOs;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AxionMarket2025.Application.Services.Ventas;

public class VentaService : IVentaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<VentaService> _logger;

    public VentaService(IUnitOfWork unitOfWork, ILogger<VentaService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Resultado<VentaDto>> ProcesarVentaAsync(Guid empleadoId, Guid? clienteId, IEnumerable<(Guid articuloId, decimal cantidad, decimal descuento)> lineas, decimal? efectivoEntregado, bool generarFactura)
    {
        try
        {
            var listadoLineas = lineas?.ToList() ?? new List<(Guid articuloId, decimal cantidad, decimal descuento)>();
            if (!listadoLineas.Any())
            {
                return Resultado<VentaDto>.Fallo("Debe agregar al menos un artículo a la venta.");
            }

            var empleado = await _unitOfWork.Empleados.ObtenerPorIdAsync(empleadoId);
            if (empleado is null)
            {
                return Resultado<VentaDto>.Fallo("Dependiente no encontrado");
            }

            Cliente? cliente = null;
            if (clienteId.HasValue)
            {
                cliente = await _unitOfWork.Clientes.ObtenerPorIdAsync(clienteId.Value);
            }

            var lineasVenta = new List<LineaVenta>();
            var movimientosAlmacen = new List<MovimientoAlmacen>();
            decimal subtotal = 0m;
            decimal descuentos = 0m;
            decimal impuestos = 0m;

            foreach (var (articuloId, cantidad, descuento) in listadoLineas)
            {
                var articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(articuloId);
                if (articulo is null)
                {
                    return Resultado<VentaDto>.Fallo("Artículo no encontrado", $"El artículo con identificador {articuloId} no existe.");
                }

                if (cantidad <= 0)
                {
                    return Resultado<VentaDto>.Fallo("Cantidad inválida", $"La cantidad para {articulo.Nombre} debe ser mayor a cero.");
                }

                if (articulo.Existencias < cantidad)
                {
                    return Resultado<VentaDto>.Fallo("Existencias insuficientes", $"No hay stock suficiente de {articulo.Nombre}.");
                }

                var subtotalLinea = Math.Round(articulo.PrecioVenta * cantidad, 2, MidpointRounding.AwayFromZero);
                var descuentoLinea = Math.Max(0, Math.Min(descuento, subtotalLinea));
                var baseImponible = subtotalLinea - descuentoLinea;
                var impuestoLinea = Math.Round(baseImponible * (articulo.Impuesto / 100m), 2, MidpointRounding.AwayFromZero);
                var totalLinea = baseImponible + impuestoLinea;

                subtotal += subtotalLinea;
                descuentos += descuentoLinea;
                impuestos += impuestoLinea;

                articulo.Existencias -= cantidad;
                articulo.ActualizadoEl = DateTime.UtcNow;
                _unitOfWork.Articulos.Actualizar(articulo);

                var linea = new LineaVenta
                {
                    ArticuloId = articulo.Id,
                    Cantidad = cantidad,
                    PrecioUnitario = articulo.PrecioVenta,
                    Descuento = descuentoLinea,
                    Impuesto = impuestoLinea,
                    TotalLinea = totalLinea
                };
                lineasVenta.Add(linea);

                movimientosAlmacen.Add(new MovimientoAlmacen
                {
                    ArticuloId = articulo.Id,
                    Cantidad = -cantidad,
                    Tipo = TipoMovimientoAlmacen.Salida,
                    Referencia = "Venta",
                    EmpleadoId = empleadoId
                });
            }

            var venta = new Venta
            {
                EmpleadoId = empleadoId,
                ClienteId = cliente?.Id,
                Subtotal = subtotal,
                Descuentos = descuentos,
                Impuestos = impuestos,
                Total = subtotal - descuentos + impuestos,
                Lineas = lineasVenta
            };

                foreach (var linea in lineasVenta)
                {
                    linea.Venta = venta;
                    linea.VentaId = venta.Id;
                }

                await _unitOfWork.Ventas.AgregarAsync(venta);

                foreach (var movimiento in movimientosAlmacen)
                {
                    movimiento.Referencia = $"Venta {venta.Id}";
                    await _unitOfWork.MovimientosAlmacen.AgregarAsync(movimiento);
                }

                var numeroTicket = $"T-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
                var ticket = new Ticket
                {
                    Numero = numeroTicket,
                    Venta = venta,
                    VentaId = venta.Id,
                    Total = venta.Total,
                    Pendiente = (efectivoEntregado ?? venta.Total) < venta.Total
                };
            await _unitOfWork.Tickets.AgregarAsync(ticket);

            Factura? factura = null;
            if (generarFactura)
            {
                    factura = new Factura
                    {
                        Numero = $"F-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                        Venta = venta,
                        VentaId = venta.Id,
                        Cliente = cliente,
                        ClienteId = cliente?.Id,
                        Total = venta.Total,
                        Impuestos = impuestos,
                        Estado = EstadoFactura.Emitida
                    };
                await _unitOfWork.Facturas.AgregarAsync(factura);
            }

                await _unitOfWork.MovimientosCaja.AgregarAsync(new MovimientoCaja
                {
                    EmpleadoId = empleadoId,
                    Importe = venta.Total,
                    Tipo = TipoMovimientoCaja.Ingreso,
                    Concepto = $"Venta {numeroTicket}"
                });

            await _unitOfWork.GuardarCambiosAsync();

            var dto = MapearVenta(venta, empleado.Nombre, cliente?.Nombre, ticket, factura);
            return Resultado<VentaDto>.Ok(dto, "Venta procesada exitosamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar la venta");
            return Resultado<VentaDto>.Fallo("No fue posible procesar la venta", ex.Message);
        }
    }

    public async Task<Resultado<IReadOnlyCollection<VentaDto>>> ObtenerVentasDelDiaAsync(DateTime fecha)
    {
        try
        {
            var ventas = await _unitOfWork.Ventas.ObtenerVentasDelDiaAsync(fecha.Date);
            var dto = ventas.Select(v => MapearVenta(v, v.Empleado?.Nombre ?? string.Empty, v.Cliente?.Nombre, v.Ticket, v.Factura)).ToList();
            return Resultado<IReadOnlyCollection<VentaDto>>.Ok(dto, "Ventas recuperadas correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener ventas del día");
            return Resultado<IReadOnlyCollection<VentaDto>>.Fallo("No fue posible cargar las ventas", ex.Message);
        }
    }

    public async Task<Resultado> ReembolsarVentaAsync(Guid ventaId, string motivo)
    {
        try
        {
            var venta = await _unitOfWork.Ventas.ObtenerVentaCompletaAsync(ventaId);
            if (venta is null)
            {
                return Resultado.Fallo("Venta no encontrada");
            }

            if (venta.Estado == EstadoVenta.Cancelada)
            {
                return Resultado.Ok("La venta ya fue cancelada previamente.");
            }

            venta.Estado = EstadoVenta.Cancelada;
            venta.ActualizadoEl = DateTime.UtcNow;

            foreach (var linea in venta.Lineas)
            {
                if (linea.Articulo is null)
                {
                    linea.Articulo = await _unitOfWork.Articulos.ObtenerPorIdAsync(linea.ArticuloId);
                }

                if (linea.Articulo is not null)
                {
                    linea.Articulo.Existencias += linea.Cantidad;
                    linea.Articulo.ActualizadoEl = DateTime.UtcNow;
                    _unitOfWork.Articulos.Actualizar(linea.Articulo);

                    await _unitOfWork.MovimientosAlmacen.AgregarAsync(new MovimientoAlmacen
                    {
                        ArticuloId = linea.Articulo.Id,
                        Cantidad = linea.Cantidad,
                        Tipo = TipoMovimientoAlmacen.Entrada,
                        Referencia = $"Reembolso {motivo}",
                        EmpleadoId = venta.EmpleadoId
                    });
                }
            }

            if (venta.Ticket is not null)
            {
                venta.Ticket.Estado = EstadoTicket.Reembolsado;
                venta.Ticket.Pendiente = false;
                _unitOfWork.Tickets.Actualizar(venta.Ticket);
            }

                await _unitOfWork.MovimientosCaja.AgregarAsync(new MovimientoCaja
                {
                    EmpleadoId = venta.EmpleadoId,
                    Importe = -venta.Total,
                    Tipo = TipoMovimientoCaja.Retiro,
                    Concepto = $"Reembolso venta {venta.Id}"
                });

            _unitOfWork.Ventas.Actualizar(venta);
            await _unitOfWork.GuardarCambiosAsync();

            return Resultado.Ok("Venta reembolsada correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reembolsar venta");
            return Resultado.Fallo("No fue posible reembolsar la venta", ex.Message);
        }
    }

    private static VentaDto MapearVenta(Venta venta, string empleadoNombre, string? clienteNombre, Ticket? ticket, Factura? factura)
    {
        var lineas = venta.Lineas
            .Select(l => new LineaVentaDto(l.ArticuloId, l.Articulo?.Nombre ?? string.Empty, l.Cantidad, l.PrecioUnitario, l.Descuento, l.Impuesto, l.TotalLinea))
            .ToList();

        return new VentaDto(
            venta.Id,
            venta.Fecha,
            empleadoNombre,
            clienteNombre,
            venta.Subtotal,
            venta.Impuestos,
            venta.Descuentos,
            venta.Total,
            venta.Estado.ToString(),
            lineas,
            ticket?.Numero,
            factura?.Numero);
    }
}
