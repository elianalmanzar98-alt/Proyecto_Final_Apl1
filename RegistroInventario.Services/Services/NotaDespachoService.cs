
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Services.Notifications;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Services;

public class NotaDespachoService(
    IDbContextFactory<AppDbContext> dbFactory,
    IStockActualizadoNotifier stockNotifier
) : IServiceResult<NotaDespacho, int>
{
    public async Task<List<NotaDespacho>> ConsultarAsync(
        string? filtro = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.NotasDespacho
            .AsNoTracking()
            .Include(n => n.Detalles)
                .ThenInclude(d => d.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(n => n.NumeroNota.ToLower().Contains(texto) ||
                                     n.DireccionEntrega.ToLower().Contains(texto) ||
                                     n.RecibidoPor.ToLower().Contains(texto) ||
                                     n.EncargadoDespacho.ToLower().Contains(texto));
        }

        if (fechaDesde.HasValue)
            query = query.Where(n => n.FechaEmision.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(n => n.FechaEmision.Date <= fechaHasta.Value.Date);

        return await query.OrderByDescending(n => n.FechaEmision)
            .ThenByDescending(n => n.NotaDespachoId)
            .ToListAsync();
    }

    public async Task<NotaDespacho?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.NotasDespacho
            .AsNoTracking()
            .Include(n => n.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(n => n.NotaDespachoId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(NotaDespacho nota)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(nota.NumeroNota))
            return (false, "Nota de Despacho - Número de nota: El número de nota es obligatorio.");

        if (string.IsNullOrWhiteSpace(nota.DireccionEntrega))
            return (false, "Nota de Despacho - Dirección de entrega: Es obligatoria.");

        if (string.IsNullOrWhiteSpace(nota.RecibidoPor))
            return (false, "Nota de Despacho - Recibido por: Indique quién recibe.");

        if (string.IsNullOrWhiteSpace(nota.EncargadoDespacho))
            return (false, "Nota de Despacho - Encargado de despacho: Es obligatorio.");

        if (nota.Detalles is null || nota.Detalles.Count == 0)
            return (false, "Nota de Despacho - Detalles: Debe agregar al menos un producto a despachar.");

        var numeroLimpio = nota.NumeroNota.Trim().ToUpper();
        var duplicada = await context.NotasDespacho
            .AnyAsync(n => n.NotaDespachoId != nota.NotaDespachoId && n.NumeroNota.ToUpper() == numeroLimpio);

        if (duplicada)
            return (false, "Nota de Despacho - Número de nota: Ya existe una nota con ese número.");

        foreach (var det in nota.Detalles)
        {
            if (det.ProductoId <= 0)
                return (false, "Nota de Despacho - Detalle: Seleccione un producto en cada línea.");

            if (det.Cantidad <= 0)
                return (false, "Nota de Despacho - Detalle: La cantidad a despachar debe ser mayor que 0.");

            if (det.PrecioUnitario <= 0)
                return (false, "Nota de Despacho - Detalle: El precio unitario debe ser mayor que 0.");

            det.Subtotal = det.Cantidad * det.PrecioUnitario;
        }

        nota.NumeroNota = numeroLimpio;
        nota.DireccionEntrega = nota.DireccionEntrega.Trim();
        nota.RecibidoPor = nota.RecibidoPor.Trim();
        nota.EncargadoDespacho = nota.EncargadoDespacho.Trim();
        nota.Observaciones = string.IsNullOrWhiteSpace(nota.Observaciones) ? null : nota.Observaciones.Trim();
        nota.TotalDespacho = nota.Detalles.Sum(d => d.Subtotal);

        if (nota.NotaDespachoId == 0)
        {
            var cantidadesAgrupadas = nota.Detalles
                .GroupBy(d => d.ProductoId)
                .Select(g => new { ProductoId = g.Key, CantidadTotal = g.Sum(x => x.Cantidad) });

            foreach (var item in cantidadesAgrupadas)
            {
                var prod = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == item.ProductoId);

                if (prod is null)
                    return (false, $"Nota de Despacho - Detalle: El producto con ID {item.ProductoId} no existe.");

                if (!prod.Activo)
                    return (false, $"Nota de Despacho - Producto ({prod.Nombre}): El producto está inactivo.");

                if (prod.StockActual < item.CantidadTotal)
                    return (false, $"Nota de Despacho - Stock ({prod.Nombre}): Cantidad solicitada ({item.CantidadTotal}) supera el stock disponible ({prod.StockActual}).");
            }

            var nuevaNota = new NotaDespacho
            {
                NumeroNota = nota.NumeroNota,
                FechaEmision = nota.FechaEmision,
                DireccionEntrega = nota.DireccionEntrega,
                RecibidoPor = nota.RecibidoPor,
                EncargadoDespacho = nota.EncargadoDespacho,
                Observaciones = nota.Observaciones,
                TotalDespacho = nota.TotalDespacho,
                Detalles = nota.Detalles.Select(d => new NotaDespachoDetalle
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            };

            context.NotasDespacho.Add(nuevaNota);

            foreach (var det in nuevaNota.Detalles)
            {
                var producto = await context.Productos.FirstAsync(p => p.ProductoId == det.ProductoId);
                var stockAnterior = producto.StockActual;
                producto.StockActual -= det.Cantidad;

                context.MovimientosInventario.Add(new MovimientoInventario
                {
                    FechaMovimiento = nuevaNota.FechaEmision,
                    TipoMovimiento = "Salida",
                    DocumentoReferencia = nuevaNota.NumeroNota,
                    Cantidad = det.Cantidad,
                    StockAnterior = stockAnterior,
                    StockPosterior = producto.StockActual,
                    MontoTotal = det.Subtotal,
                    Responsable = nuevaNota.EncargadoDespacho,
                    ProductoId = producto.ProductoId
                });
            }

            await context.SaveChangesAsync();

            await StockActualizadoPublisher.PublicarAsync(
                context,
                stockNotifier,
                nuevaNota.Detalles.Select(detalle => detalle.ProductoId));

            return (true, "Nota de despacho registrada, stock descontado y movimiento de salida generado.");
        }

        var existente = await context.NotasDespacho
            .Include(n => n.Detalles)
            .FirstOrDefaultAsync(n => n.NotaDespachoId == nota.NotaDespachoId);

        if (existente is null)
            return (false, "Nota de Despacho: No se encontró la nota a modificar.");

        var productosAfectados = existente.Detalles
            .Select(detalle => detalle.ProductoId)
            .Concat(nota.Detalles.Select(detalle => detalle.ProductoId))
            .Distinct()
            .ToArray();

        foreach (var detAnterior in existente.Detalles)
        {
            var prodAnterior = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == detAnterior.ProductoId);

            if (prodAnterior is not null)
                prodAnterior.StockActual += detAnterior.Cantidad;
        }

        var cantidadesNuevas = nota.Detalles
            .GroupBy(d => d.ProductoId)
            .Select(g => new { ProductoId = g.Key, CantidadTotal = g.Sum(x => x.Cantidad) });

        foreach (var item in cantidadesNuevas)
        {
            var prod = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == item.ProductoId);

            if (prod is null || prod.StockActual < item.CantidadTotal)
            {
                foreach (var detAnterior in existente.Detalles)
                {
                    var prodRev = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == detAnterior.ProductoId);

                    if (prodRev is not null)
                        prodRev.StockActual -= detAnterior.Cantidad;
                }

                return (false, $"Nota de Despacho - Stock: Stock insuficiente para el producto ID {item.ProductoId} (Disponible: {prod?.StockActual ?? 0}).");
            }
        }

        existente.NumeroNota = nota.NumeroNota;
        existente.FechaEmision = nota.FechaEmision;
        existente.DireccionEntrega = nota.DireccionEntrega;
        existente.RecibidoPor = nota.RecibidoPor;
        existente.EncargadoDespacho = nota.EncargadoDespacho;
        existente.Observaciones = nota.Observaciones;
        existente.TotalDespacho = nota.TotalDespacho;

        context.NotaDespachoDetalles.RemoveRange(existente.Detalles);

        existente.Detalles = nota.Detalles.Select(d => new NotaDespachoDetalle
        {
            NotaDespachoId = existente.NotaDespachoId,
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList();

        foreach (var det in existente.Detalles)
        {
            var producto = await context.Productos.FirstAsync(p => p.ProductoId == det.ProductoId);
            var stockAnterior = producto.StockActual;
            producto.StockActual -= det.Cantidad;

            context.MovimientosInventario.Add(new MovimientoInventario
            {
                FechaMovimiento = existente.FechaEmision,
                TipoMovimiento = "Salida",
                DocumentoReferencia = $"{existente.NumeroNota}-MOD",
                Cantidad = det.Cantidad,
                StockAnterior = stockAnterior,
                StockPosterior = producto.StockActual,
                MontoTotal = det.Subtotal,
                Responsable = existente.EncargadoDespacho,
                ProductoId = producto.ProductoId
            });
        }

        await context.SaveChangesAsync();

        await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, productosAfectados);

        return (true, "Nota de despacho modificada y existencias actualizadas.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var nota = await context.NotasDespacho
            .Include(n => n.Detalles)
            .FirstOrDefaultAsync(n => n.NotaDespachoId == id);

        if (nota is null)
            return (false, "Nota de Despacho: No se encontró la nota a eliminar.");

        var productoIdsAfectados = nota.Detalles.Select(detalle => detalle.ProductoId).ToArray();

        foreach (var det in nota.Detalles)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == det.ProductoId);

            if (producto is not null)
                producto.StockActual += det.Cantidad;
        }

        context.NotasDespacho.Remove(nota);

        await context.SaveChangesAsync();

        await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, productoIdsAfectados);

        return (true, "Nota de despacho eliminada y existencias devueltas al inventario.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(NotaDespacho nota)
    {
        var resultado = await GuardarAsync(nota);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("NotaDespacho.ErrorGuardar", resultado.Mensaje));
    }

    public async Task<Result<NotaDespacho?>> Buscar(int id)
    {
        var nota = await BuscarPorIdAsync(id);

        return nota;
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("NotaDespacho.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<NotaDespacho>>> GetList(
        Expression<Func<NotaDespacho, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.NotasDespacho
            .Where(criterio)
            .AsNoTracking()
            .Include(n => n.Detalles)
                .ThenInclude(d => d.Producto)
            .ToListAsync();
    }
}
