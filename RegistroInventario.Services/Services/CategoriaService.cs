using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Shared.Contracts;

namespace RegistroInventario.Services;

public class CategoriaService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<List<ResumenCategoria>> ResumenProductosAsync(
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var categoriasQuery = context.Categorias
            .AsNoTracking()
            .Where(c => !c.Eliminado && c.Activa);

        if (fechaDesde.HasValue)
            categoriasQuery = categoriasQuery.Where(c => c.FechaRegistro.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            categoriasQuery = categoriasQuery.Where(c => c.FechaRegistro.Date <= fechaHasta.Value.Date);

        var categorias = await categoriasQuery
            .OrderBy(c => c.Nombre)
            .Select(c => new { c.CategoriaId, c.Nombre })
            .ToListAsync();

        if (categorias.Count == 0)
            return [];

        var categoriaIds = categorias.Select(c => c.CategoriaId).ToList();
        var productos = await context.Productos
            .AsNoTracking()
            .Where(p => categoriaIds.Contains(p.CategoriaId) && p.Activo && !p.Eliminado)
            .Select(p => new { p.CategoriaId, p.StockActual, p.PrecioCompra })
            .ToListAsync();

        var productosPorCategoria = productos
            .GroupBy(p => p.CategoriaId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.ToList());

        return categorias.Select(categoria =>
        {
            if (!productosPorCategoria.TryGetValue(categoria.CategoriaId, out var productosCategoria))
                return new ResumenCategoria(categoria.Nombre, 0);

            return new ResumenCategoria(
                categoria.Nombre,
                productosCategoria.Count,
                productosCategoria.Sum(producto => (long)producto.StockActual),
                productosCategoria.Sum(producto => producto.StockActual * producto.PrecioCompra));
        }).ToList();
    }

    public async Task<List<Categoria>> ConsultarAsync(
        string? filtro = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        bool? soloActivas = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.Categorias.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(c => c.Nombre.ToLower().Contains(texto) ||
                                     (c.Descripcion != null && c.Descripcion.ToLower().Contains(texto)));
        }

        if (soloActivas.HasValue)
            query = query.Where(c => c.Activa == soloActivas.Value);

        if (fechaDesde.HasValue)
            query = query.Where(c => c.FechaRegistro.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(c => c.FechaRegistro.Date <= fechaHasta.Value.Date);

        return await query.OrderBy(c => c.Nombre).ToListAsync();
    }

    public async Task<Categoria?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.CategoriaId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(Categoria categoria)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            return (false, "Categoría - Nombre: El nombre de la categoría es obligatorio.");

        var duplicada = await context.Categorias
            .AnyAsync(c => c.CategoriaId != categoria.CategoriaId &&
                           c.Nombre.ToLower() == categoria.Nombre.Trim().ToLower());
        if (duplicada)
            return (false, "Categoría - Nombre: Ya existe una categoría con ese nombre.");

        categoria.Nombre = categoria.Nombre.Trim();
        categoria.Descripcion = string.IsNullOrWhiteSpace(categoria.Descripcion) ? null : categoria.Descripcion.Trim();

        if (categoria.CategoriaId == 0)
        {
            context.Categorias.Add(categoria);
            await context.SaveChangesAsync();
            return (true, "Categoría registrada correctamente.");
        }

        var existente = await context.Categorias.FindAsync(categoria.CategoriaId);
        if (existente is null)
            return (false, "Categoría: No se encontró el registro a modificar.");

        existente.Nombre = categoria.Nombre;
        existente.Descripcion = categoria.Descripcion;
        existente.FechaRegistro = categoria.FechaRegistro;
        existente.Activa = categoria.Activa;

        await context.SaveChangesAsync();
        return (true, "Categoría modificada correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var categoria = await context.Categorias
            .Include(c => c.Productos)
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        if (categoria is null)
            return (false, "Categoría: No se encontró el registro a eliminar.");

        if (categoria.Productos.Count > 0)
            return (false, "Categoría: No se puede eliminar porque tiene productos asociados.");

        context.Categorias.Remove(categoria);
        await context.SaveChangesAsync();
        return (true, "Categoría eliminada correctamente.");
    }
}