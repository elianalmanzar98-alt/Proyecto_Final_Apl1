using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;

namespace RegistroInventario.Services;

public class MovimientoInventarioService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<List<MovimientoInventario>> ConsultarAsync(
        string? filtro = null,
        string? tipoMovimiento = null,
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(m => m.DocumentoReferencia.ToLower().Contains(texto) ||
                                     m.Responsable.ToLower().Contains(texto) ||
                                     (m.Producto != null && (m.Producto.Nombre.ToLower().Contains(texto) || m.Producto.Codigo.ToLower().Contains(texto))));
        }

        if (!string.IsNullOrWhiteSpace(tipoMovimiento) && tipoMovimiento != "Todos")
            query = query.Where(m => m.TipoMovimiento == tipoMovimiento);

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(m => m.ProductoId == productoId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(m => m.FechaMovimiento.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(m => m.FechaMovimiento.Date <= fechaHasta.Value.Date);

        return await query.OrderByDescending(m => m.FechaMovimiento)
            .ThenByDescending(m => m.MovimientoInventarioId)
            .ToListAsync();
    }

    public async Task<MovimientoInventario?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Producto)
            .FirstOrDefaultAsync(m => m.MovimientoInventarioId == id);
    }
}