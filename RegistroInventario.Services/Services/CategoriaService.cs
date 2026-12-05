
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Shared.Contracts;

namespace RegistroInventario.Services;

public class CategoriaService(
    IDbContextFactory<AppDbContext> dbFactory
) : Aplicada1.Core.IServiceResult<Categoria, int>
{
    public async Task<Result> Guardar(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            return Result.Failure(new Error("Categoria.NombreObligatorio", "El nombre de la categoría es obligatorio."));

        await using var context = await dbFactory.CreateDbContextAsync();

        var duplicada = await context.Categorias
            .AnyAsync(c => c.CategoriaId != categoria.CategoriaId &&
                           c.Nombre.ToLower() == categoria.Nombre.Trim().ToLower());

        if (duplicada)
            return Result.Failure(new Error("Categoria.NombreDuplicado", "Ya existe una categoría con ese nombre."));

        categoria.Nombre = categoria.Nombre.Trim();
        categoria.Descripcion = string.IsNullOrWhiteSpace(categoria.Descripcion)
            ? null
            : categoria.Descripcion.Trim();

        if (!await Existe(categoria.CategoriaId))
        {
            var inserto = await Insertar(categoria);

            return inserto
                ? Result.Success(true)
                : Result.Failure(new Error("Categoria.ErrorRegistrar", "No se pudo registrar la categoría."));
        }

        var modifico = await Modificar(categoria);

        return modifico
            ? Result.Success(true)
            : Result.Failure(new Error("Categoria.ErrorModificar", "No se pudo modificar la categoría."));
    }

    private async Task<bool> Existe(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Categorias
            .AnyAsync(c => c.CategoriaId == id);
    }

    private async Task<bool> Insertar(Categoria categoria)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        context.Categorias.Add(categoria);

        return await context.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Categoria categoria)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        context.Categorias.Update(categoria);

        return await context.SaveChangesAsync() > 0;
    }

    public async Task<Result<Categoria?>> Buscar(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoriaId == id);
    }

    public async Task<Result<List<Categoria>>> GetList(Expression<Func<Categoria, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Categorias
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var categoria = await context.Categorias
            .Include(c => c.Productos)
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        if (categoria is null)
            return Result.Failure(new Error("Categoria.NoEncontradaEliminar", "No se encontró el registro a eliminar."));

        if (categoria.Productos.Count > 0)
            return Result.Failure(new Error("Categoria.TieneProductos", "No se puede eliminar porque tiene productos asociados."));

        context.Categorias.Remove(categoria);

        var eliminado = await context.SaveChangesAsync() > 0;

        return eliminado
            ? Result.Success(true)
            : Result.Failure(new Error("Categoria.ErrorEliminar", "No se pudo eliminar la categoría."));
    }

    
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
}
