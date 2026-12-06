
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Services.Notifications;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Services;

public class InformeBajaService(
    IDbContextFactory<AppDbContext> dbFactory,
    IStockActualizadoNotifier stockNotifier)
    : IServiceResult<InformeBaja, int>
{
    public async Task<List<InformeBaja>> ConsultarAsync(
        string? filtro = null,
        string? motivo = null,
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.InformesBaja
            .AsNoTracking()
            .Include(b => b.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(b => b.NumeroInforme.ToLower().Contains(texto) ||
                                     b.Responsable.ToLower().Contains(texto) ||
                                     (b.Observaciones != null && b.Observaciones.ToLower().Contains(texto)) ||
                                     (b.Producto != null && (b.Producto.Nombre.ToLower().Contains(texto) || b.Producto.Codigo.ToLower().Contains(texto))));
        }

        if (!string.IsNullOrWhiteSpace(motivo) && motivo != "Todos")
            query = query.Where(b => b.Motivo == motivo);

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(b => b.ProductoId == productoId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(b => b.FechaBaja.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(b => b.FechaBaja.Date <= fechaHasta.Value.Date);

        return await query.OrderByDescending(b => b.FechaBaja)
            .ThenByDescending(b => b.InformeBajaId)
            .ToListAsync();
    }

    public async Task<InformeBaja?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.InformesBaja
            .AsNoTracking()
            .Include(b => b.Producto)
            .FirstOrDefaultAsync(b => b.InformeBajaId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(InformeBaja informe)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(informe.NumeroInforme))
            return (false, "Informe de Baja - Número de informe: El número de informe es obligatorio.");

        if (string.IsNullOrWhiteSpace(informe.Motivo))
            return (false, "Informe de Baja - Motivo: El motivo de baja es obligatorio.");

        if (informe.CantidadAfectada <= 0)
            return (false, "Informe de Baja - Cantidad afectada: Debe ser mayor que 0.");

        if (string.IsNullOrWhiteSpace(informe.Responsable))
            return (false, "Informe de Baja - Responsable: El responsable es obligatorio.");

        var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == informe.ProductoId);
        if (producto is null)
            return (false, "Informe de Baja - Producto: Seleccione un producto válido.");

        var numeroLimpio = informe.NumeroInforme.Trim().ToUpper();
        var duplicado = await context.InformesBaja
            .AnyAsync(b => b.InformeBajaId != informe.InformeBajaId && b.NumeroInforme.ToUpper() == numeroLimpio);
        if (duplicado)
            return (false, "Informe de Baja - Número de informe: Ya existe un informe con ese número.");

        informe.NumeroInforme = numeroLimpio;
        informe.Motivo = informe.Motivo.Trim();
        informe.Responsable = informe.Responsable.Trim();
        informe.Observaciones = string.IsNullOrWhiteSpace(informe.Observaciones) ? null : informe.Observaciones.Trim();

        if (informe.InformeBajaId == 0)
        {
            if (producto.StockActual < informe.CantidadAfectada)
                return (false, $"Informe de Baja - Cantidad afectada: Stock insuficiente (Disponible: {producto.StockActual}).");

            var stockAnterior = producto.StockActual;
            producto.StockActual -= informe.CantidadAfectada;

            context.InformesBaja.Add(informe);
            context.MovimientosInventario.Add(new MovimientoInventario
            {
                FechaMovimiento = informe.FechaBaja,
                TipoMovimiento = "Baja",
                DocumentoReferencia = informe.NumeroInforme,
                Cantidad = informe.CantidadAfectada,
                StockAnterior = stockAnterior,
                StockPosterior = producto.StockActual,
                MontoTotal = informe.CantidadAfectada * producto.PrecioCompra,
                Responsable = informe.Responsable,
                ProductoId = producto.ProductoId
            });

            await context.SaveChangesAsync();
            await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, [producto.ProductoId]);
            return (true, "Informe de baja registrado y stock actualizado correctamente.");
        }

        var existente = await context.InformesBaja.FindAsync(informe.InformeBajaId);
        if (existente is null)
            return (false, "Informe de Baja: No se encontró el registro a modificar.");

        var productoIdAnterior = existente.ProductoId;
        var productoAnterior = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == existente.ProductoId);
        if (productoAnterior is not null)
            productoAnterior.StockActual += existente.CantidadAfectada;

        var productoDestino = existente.ProductoId == producto.ProductoId ? producto : producto;
        if (productoDestino.StockActual < informe.CantidadAfectada)
        {
            if (productoAnterior is not null)
                productoAnterior.StockActual -= existente.CantidadAfectada;
            return (false, $"Informe de Baja - Cantidad afectada: Stock insuficiente (Disponible: {productoDestino.StockActual}).");
        }

        var stockPrevio = productoDestino.StockActual;
        productoDestino.StockActual -= informe.CantidadAfectada;

        existente.NumeroInforme = informe.NumeroInforme;
        existente.FechaBaja = informe.FechaBaja;
        existente.Motivo = informe.Motivo;
        existente.CantidadAfectada = informe.CantidadAfectada;
        existente.Observaciones = informe.Observaciones;
        existente.Responsable = informe.Responsable;
        existente.ProductoId = informe.ProductoId;

        context.MovimientosInventario.Add(new MovimientoInventario
        {
            FechaMovimiento = informe.FechaBaja,
            TipoMovimiento = "Baja",
            DocumentoReferencia = $"{informe.NumeroInforme}-MOD",
            Cantidad = informe.CantidadAfectada,
            StockAnterior = stockPrevio,
            StockPosterior = productoDestino.StockActual,
            MontoTotal = informe.CantidadAfectada * productoDestino.PrecioCompra,
            Responsable = informe.Responsable,
            ProductoId = productoDestino.ProductoId
        });

        await context.SaveChangesAsync();
        await StockActualizadoPublisher.PublicarAsync(
            context,
            stockNotifier,
            [productoIdAnterior, productoDestino.ProductoId]);

        return (true, "Informe de baja modificado y stock actualizado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var informe = await context.InformesBaja.FirstOrDefaultAsync(b => b.InformeBajaId == id);
        if (informe is null)
            return (false, "Informe de Baja: No se encontró el registro a eliminar.");

        var productoId = informe.ProductoId;
        var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == informe.ProductoId);
        if (producto is not null)
            producto.StockActual += informe.CantidadAfectada;

        context.InformesBaja.Remove(informe);
        await context.SaveChangesAsync();
        await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, [productoId]);

        return (true, "Informe de baja eliminado y existencia devuelta al inventario.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(InformeBaja informe)
    {
        var resultado = await GuardarAsync(informe);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("InformeBaja.ErrorGuardar", resultado.Mensaje));
    }

    public async Task<Result<InformeBaja?>> Buscar(int id)
    {
        var informe = await BuscarPorIdAsync(id);
        return informe;
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("InformeBaja.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<InformeBaja>>> GetList(
        Expression<Func<InformeBaja, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.InformesBaja
            .Where(criterio)
            .AsNoTracking()
            .Include(b => b.Producto)
            .ToListAsync();
    }
}
