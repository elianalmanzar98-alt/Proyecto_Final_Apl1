
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using System.Linq.Expressions;

namespace RegistroInventario.Services;

public class TareaCaducidadService(IDbContextFactory<AppDbContext> dbFactory)
    : IServiceResult<TareaCaducidad, int>
{
    public async Task<List<TareaCaducidad>> ConsultarAsync(
        string? filtro = null,
        string? prioridad = null,
        bool? soloCompletadas = null,
        int? productoId = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.TareasCaducidades
            .AsNoTracking()
            .Include(t => t.Producto)
            .Where(t => !t.Eliminado)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(t => t.Titulo.ToLower().Contains(texto) ||
                                     (t.Producto != null &&
                                      (t.Producto.Nombre.ToLower().Contains(texto) ||
                                       t.Producto.Codigo.ToLower().Contains(texto))));
        }

        if (!string.IsNullOrWhiteSpace(prioridad) && prioridad != "Todas")
            query = query.Where(t => t.Prioridad == prioridad);

        if (soloCompletadas.HasValue)
            query = query.Where(t => t.Completada == soloCompletadas.Value);

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(t => t.ProductoId == productoId.Value);

        return await query
            .OrderBy(t => t.Completada)
            .ThenBy(t => t.FechaProgramada)
            .ThenByDescending(t => t.TareaCaducidadId)
            .ToListAsync();
    }

    public async Task<TareaCaducidad?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.TareasCaducidades
            .AsNoTracking()
            .Include(t => t.Producto)
            .FirstOrDefaultAsync(t => t.TareaCaducidadId == id && !t.Eliminado);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(TareaCaducidad tarea)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(tarea.Titulo))
                return (false, "El título de la tarea es obligatorio.");

            if (tarea.ProductoId.HasValue && tarea.ProductoId.Value <= 0)
                tarea.ProductoId = null;

            await using var context = await dbFactory.CreateDbContextAsync();

            if (tarea.TareaCaducidadId == 0)
            {
                tarea.Eliminado = false;
                context.TareasCaducidades.Add(tarea);
            }
            else
            {
                var existente = await context.TareasCaducidades
                    .FirstOrDefaultAsync(t => t.TareaCaducidadId == tarea.TareaCaducidadId && !t.Eliminado);

                if (existente is null)
                    return (false, "No se encontró la tarea indicada.");

                existente.Titulo = tarea.Titulo.Trim();
                existente.FechaProgramada = tarea.FechaProgramada;
                existente.Prioridad = tarea.Prioridad;
                existente.Completada = tarea.Completada;
                existente.ProductoId = tarea.ProductoId;
            }

            await context.SaveChangesAsync();
            return (true, "Tarea guardada correctamente.");
        }
        catch (Exception ex)
        {
            return (false, $"Error al guardar la tarea: {ex.Message}");
        }
    }

    public async Task<(bool Exito, string Mensaje)> AlternarCompletadaAsync(int id)
    {
        try
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var tarea = await context.TareasCaducidades
                .FirstOrDefaultAsync(t => t.TareaCaducidadId == id && !t.Eliminado);

            if (tarea is null)
                return (false, "No se encontró la tarea indicada.");

            tarea.Completada = !tarea.Completada;
            await context.SaveChangesAsync();

            return (true, tarea.Completada ? "Tarea marcada como completada." : "Tarea marcada como pendiente.");
        }
        catch (Exception ex)
        {
            return (false, $"Error al actualizar el estado de la tarea: {ex.Message}");
        }
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        try
        {
            await using var context = await dbFactory.CreateDbContextAsync();

            var tarea = await context.TareasCaducidades
                .FirstOrDefaultAsync(t => t.TareaCaducidadId == id && !t.Eliminado);

            if (tarea is null)
                return (false, "No se encontró la tarea indicada.");

            tarea.Eliminado = true;
            await context.SaveChangesAsync();

            return (true, "Tarea eliminada correctamente.");
        }
        catch (Exception ex)
        {
            return (false, $"Error al eliminar la tarea: {ex.Message}");
        }
    }

    public async Task<Result> Guardar(TareaCaducidad tarea)
    {
        var resultado = await GuardarAsync(tarea);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("TareaCaducidad.Guardar", resultado.Mensaje));
    }

    public async Task<Result<TareaCaducidad?>> Buscar(int id)
    {
        return await BuscarPorIdAsync(id);
    }

    public async Task<Result<List<TareaCaducidad>>> GetList(
        Expression<Func<TareaCaducidad, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.TareasCaducidades
            .AsNoTracking()
            .Where(criterio)
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("TareaCaducidad.Eliminar", resultado.Mensaje));
    }
}
