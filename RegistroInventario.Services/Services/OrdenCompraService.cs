using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Services.Notifications;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Services;

public class OrdenCompraService(
    IDbContextFactory<AppDbContext> dbFactory,
    IStockActualizadoNotifier stockNotifier
) : IServiceResult<OrdenCompra, int>
{
    public async Task<List<OrdenCompra>> ConsultarAsync(
        string? filtro = null,
        string? estado = null,
        int? proveedorId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.OrdenesCompra
            .AsNoTracking()
            .Include(o => o.Proveedor)
            .Include(o => o.Detalles)
                .ThenInclude(d => d.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(o => o.NumeroOrden.ToLower().Contains(texto) ||
                                     o.Responsable.ToLower().Contains(texto) ||
                                     (o.Proveedor != null && o.Proveedor.Nombre.ToLower().Contains(texto)));
        }

        if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
            query = query.Where(o => o.Estado == estado);

        if (proveedorId.HasValue && proveedorId.Value > 0)
            query = query.Where(o => o.ProveedorId == proveedorId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(o => o.FechaOrden.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(o => o.FechaOrden.Date <= fechaHasta.Value.Date);

        return await query.OrderByDescending(o => o.FechaOrden)
            .ThenByDescending(o => o.OrdenCompraId)
            .ToListAsync();
    }

    public async Task<OrdenCompra?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.OrdenesCompra
            .AsNoTracking()
            .Include(o => o.Proveedor)
            .Include(o => o.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(o => o.OrdenCompraId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(OrdenCompra orden)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(orden.NumeroOrden))
            return (false, "Orden de Compra - Número de orden: El número de orden es obligatorio.");

        if (string.IsNullOrWhiteSpace(orden.Responsable))
            return (false, "Orden de Compra - Responsable: Indique el responsable.");

        if (string.IsNullOrWhiteSpace(orden.Estado))
            return (false, "Orden de Compra - Estado: El estado es obligatorio.");

        if (orden.ProveedorId <= 0 || !await context.Proveedores.AnyAsync(p => p.ProveedorId == orden.ProveedorId))
            return (false, "Orden de Compra - Proveedor: Seleccione un proveedor válido.");

        if (orden.Detalles is null || orden.Detalles.Count == 0)
            return (false, "Orden de Compra - Detalles: Debe agregar al menos un producto al detalle.");

        var numeroLimpio = orden.NumeroOrden.Trim().ToUpper();
        var duplicada = await context.OrdenesCompra
            .AnyAsync(o => o.OrdenCompraId != orden.OrdenCompraId && o.NumeroOrden.ToUpper() == numeroLimpio);

        if (duplicada)
            return (false, "Orden de Compra - Número de orden: Ya existe una orden con ese número.");

        foreach (var det in orden.Detalles)
        {
            if (det.ProductoId <= 0)
                return (false, "Orden de Compra - Detalle: Seleccione un producto en cada línea.");

            if (det.Cantidad <= 0)
                return (false, "Orden de Compra - Detalle: La cantidad debe ser mayor que 0.");

            if (det.CostoUnitario <= 0)
                return (false, "Orden de Compra - Detalle: El costo unitario debe ser mayor que 0.");

            det.Subtotal = det.Cantidad * det.CostoUnitario;
            det.NumeroLote = string.IsNullOrWhiteSpace(det.NumeroLote) ? null : det.NumeroLote.Trim().ToUpper();
        }

        orden.NumeroOrden = numeroLimpio;
        orden.Responsable = orden.Responsable.Trim();
        orden.Estado = orden.Estado.Trim();
        orden.TotalOrden = orden.Detalles.Sum(d => d.Subtotal);

        if (orden.OrdenCompraId == 0)
        {
            var nuevaOrden = new OrdenCompra
            {
                NumeroOrden = orden.NumeroOrden,
                FechaOrden = orden.FechaOrden,
                Estado = orden.Estado,
                Responsable = orden.Responsable,
                TotalOrden = orden.TotalOrden,
                ProveedorId = orden.ProveedorId,
                Detalles = orden.Detalles.Select(d => new OrdenCompraDetalle
                {
                    ProductoId = d.ProductoId,
                    NumeroLote = d.NumeroLote,
                    FechaVencimiento = d.FechaVencimiento,
                    Cantidad = d.Cantidad,
                    CostoUnitario = d.CostoUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            };

            context.OrdenesCompra.Add(nuevaOrden);

            var actualizaStockNuevo = string.Equals(nuevaOrden.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase);

            if (actualizaStockNuevo)
            {
                var resultadoLiquidacion = await AplicarEntradaInventarioAsync(context, nuevaOrden);

                if (!resultadoLiquidacion.Exito)
                    return resultadoLiquidacion;
            }

            await context.SaveChangesAsync();

            if (actualizaStockNuevo)
                await StockActualizadoPublisher.PublicarAsync(
                    context,
                    stockNotifier,
                    nuevaOrden.Detalles.Select(detalle => detalle.ProductoId));

            return (true, string.Equals(nuevaOrden.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase)
                ? "Orden de compra guardada, liquidada e inventario actualizado."
                : "Orden de compra registrada correctamente.");
        }

        var existente = await context.OrdenesCompra
            .Include(o => o.Detalles)
            .FirstOrDefaultAsync(o => o.OrdenCompraId == orden.OrdenCompraId);

        if (existente is null)
            return (false, "Orden de Compra: No se encontró la orden a modificar.");

        var yaEstabaLiquidada = string.Equals(existente.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase);

        existente.NumeroOrden = orden.NumeroOrden;
        existente.FechaOrden = orden.FechaOrden;
        existente.Estado = orden.Estado;
        existente.Responsable = orden.Responsable;
        existente.ProveedorId = orden.ProveedorId;
        existente.TotalOrden = orden.TotalOrden;

        context.OrdenCompraDetalles.RemoveRange(existente.Detalles);

        existente.Detalles = orden.Detalles.Select(d => new OrdenCompraDetalle
        {
            OrdenCompraId = existente.OrdenCompraId,
            ProductoId = d.ProductoId,
            NumeroLote = d.NumeroLote,
            FechaVencimiento = d.FechaVencimiento,
            Cantidad = d.Cantidad,
            CostoUnitario = d.CostoUnitario,
            Subtotal = d.Subtotal
        }).ToList();

        var actualizaStock = !yaEstabaLiquidada &&
            string.Equals(existente.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase);

        if (actualizaStock)
        {
            var resultadoLiquidacion = await AplicarEntradaInventarioAsync(context, existente);

            if (!resultadoLiquidacion.Exito)
                return resultadoLiquidacion;
        }

        await context.SaveChangesAsync();

        if (actualizaStock)
            await StockActualizadoPublisher.PublicarAsync(
                context,
                stockNotifier,
                existente.Detalles.Select(detalle => detalle.ProductoId));

        return (true, "Orden de compra modificada correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> LiquidarAsync(
        int ordenCompraId,
        string? responsable = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var orden = await context.OrdenesCompra
            .Include(o => o.Detalles)
            .FirstOrDefaultAsync(o => o.OrdenCompraId == ordenCompraId);

        if (orden is null)
            return (false, "Orden de Compra: No se encontró la orden indicada.");

        if (string.Equals(orden.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase))
            return (false, "Orden de Compra: Esta orden ya se encuentra liquidada.");

        if (orden.Detalles.Count == 0)
            return (false, "Orden de Compra: No se puede liquidar una orden sin detalles.");

        orden.Estado = "Liquidada";

        if (!string.IsNullOrWhiteSpace(responsable))
            orden.Responsable = responsable.Trim();

        var resultado = await AplicarEntradaInventarioAsync(context, orden);

        if (!resultado.Exito)
            return resultado;

        await context.SaveChangesAsync();

        await StockActualizadoPublisher.PublicarAsync(
            context,
            stockNotifier,
            orden.Detalles.Select(detalle => detalle.ProductoId));

        return (true, "Orden de compra liquidada, stock actualizado y movimiento de entrada registrado.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var orden = await context.OrdenesCompra
            .Include(o => o.Detalles)
            .FirstOrDefaultAsync(o => o.OrdenCompraId == id);

        if (orden is null)
            return (false, "Orden de Compra: No se encontró la orden a eliminar.");

        if (string.Equals(orden.Estado, "Liquidada", StringComparison.OrdinalIgnoreCase))
            return (false, "Orden de Compra: No se puede eliminar una orden ya liquidada; registre un ajuste o baja si es necesario.");

        context.OrdenesCompra.Remove(orden);
        await context.SaveChangesAsync();

        return (true, "Orden de compra eliminada correctamente.");
    }

    private static async Task<(bool Exito, string Mensaje)> AplicarEntradaInventarioAsync(
        AppDbContext context,
        OrdenCompra orden)
    {
        foreach (var det in orden.Detalles)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == det.ProductoId);

            if (producto is null)
                return (false, $"Orden de Compra - Detalle: El producto con ID {det.ProductoId} no existe.");

            var stockAnterior = producto.StockActual;
            producto.StockActual += det.Cantidad;
            producto.PrecioCompra = det.CostoUnitario;

            if (det.FechaVencimiento.HasValue)
                producto.FechaVencimiento = det.FechaVencimiento.Value;

            context.MovimientosInventario.Add(new MovimientoInventario
            {
                FechaMovimiento = DateTime.Today,
                TipoMovimiento = "Entrada",
                DocumentoReferencia = orden.NumeroOrden,
                Cantidad = det.Cantidad,
                StockAnterior = stockAnterior,
                StockPosterior = producto.StockActual,
                MontoTotal = det.Subtotal,
                Responsable = orden.Responsable,
                ProductoId = producto.ProductoId
            });
        }

        return (true, "Entrada aplicada.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(OrdenCompra orden)
    {
        var resultado = await GuardarAsync(orden);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("OrdenCompra.ErrorGuardar", resultado.Mensaje));
    }

    public async Task<Result<OrdenCompra?>> Buscar(int id)
    {
        var orden = await BuscarPorIdAsync(id);

        return orden;
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("OrdenCompra.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<OrdenCompra>>> GetList(
        Expression<Func<OrdenCompra, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.OrdenesCompra
            .Where(criterio)
            .AsNoTracking()
            .Include(o => o.Proveedor)
            .Include(o => o.Detalles)
                .ThenInclude(d => d.Producto)
            .ToListAsync();
    }
}
