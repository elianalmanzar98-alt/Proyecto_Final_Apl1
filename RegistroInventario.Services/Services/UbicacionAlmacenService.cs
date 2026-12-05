
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using System.Linq.Expressions;

namespace RegistroInventario.Services;

public class UbicacionAlmacenService(IDbContextFactory<AppDbContext> dbFactory)
    : IServiceResult<UbicacionAlmacen, int>
{
    public async Task<List<UbicacionAlmacen>> ConsultarAsync(
        string? filtro = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        bool? soloOcupadas = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.UbicacionesAlmacen.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(u => u.Codigo.ToLower().Contains(texto) ||
                                     u.Zona.ToLower().Contains(texto));
        }

        if (soloOcupadas.HasValue)
            query = query.Where(u => u.Ocupada == soloOcupadas.Value);

        if (fechaDesde.HasValue)
            query = query.Where(u => u.FechaCreacion.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(u => u.FechaCreacion.Date <= fechaHasta.Value.Date);

        return await query.OrderBy(u => u.Codigo).ToListAsync();
    }

    public async Task<UbicacionAlmacen?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.UbicacionesAlmacen.AsNoTracking().FirstOrDefaultAsync(u => u.UbicacionAlmacenId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(UbicacionAlmacen ubicacion)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(ubicacion.Codigo))
            return (false, "Ubicación - Código: El código de ubicación es obligatorio.");

        if (string.IsNullOrWhiteSpace(ubicacion.Zona))
            return (false, "Ubicación - Zona: El pasillo o zona es obligatorio.");

        if (ubicacion.CapacidadMaxima <= 0)
            return (false, "Ubicación - Capacidad máxima: Debe ser mayor que 0.");

        var codigoLimpio = ubicacion.Codigo.Trim().ToUpper();
        var duplicada = await context.UbicacionesAlmacen
            .AnyAsync(u => u.UbicacionAlmacenId != ubicacion.UbicacionAlmacenId &&
                           u.Codigo.ToUpper() == codigoLimpio);
        if (duplicada)
            return (false, "Ubicación - Código: Ya existe una ubicación con ese código.");

        ubicacion.Codigo = codigoLimpio;
        ubicacion.Zona = ubicacion.Zona.Trim();

        if (ubicacion.UbicacionAlmacenId == 0)
        {
            context.UbicacionesAlmacen.Add(ubicacion);
            await context.SaveChangesAsync();
            return (true, "Ubicación de almacén registrada correctamente.");
        }

        var existente = await context.UbicacionesAlmacen.FindAsync(ubicacion.UbicacionAlmacenId);
        if (existente is null)
            return (false, "Ubicación: No se encontró el registro a modificar.");

        existente.Codigo = ubicacion.Codigo;
        existente.Zona = ubicacion.Zona;
        existente.CapacidadMaxima = ubicacion.CapacidadMaxima;
        existente.FechaCreacion = ubicacion.FechaCreacion;
        existente.Ocupada = ubicacion.Ocupada;

        await context.SaveChangesAsync();
        return (true, "Ubicación de almacén modificada correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var ubicacion = await context.UbicacionesAlmacen
            .Include(u => u.Productos)
            .FirstOrDefaultAsync(u => u.UbicacionAlmacenId == id);

        if (ubicacion is null)
            return (false, "Ubicación: No se encontró el registro a eliminar.");

        if (ubicacion.Productos.Count > 0)
            return (false, "Ubicación: No se puede eliminar porque tiene productos asignados.");

        context.UbicacionesAlmacen.Remove(ubicacion);
        await context.SaveChangesAsync();
        return (true, "Ubicación de almacén eliminada correctamente.");
    }

    public async Task<Result> Guardar(UbicacionAlmacen ubicacion)
    {
        var resultado = await GuardarAsync(ubicacion);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("UbicacionAlmacen.Guardar", resultado.Mensaje));
    }

    public async Task<Result<UbicacionAlmacen?>> Buscar(int id)
    {
        return await BuscarPorIdAsync(id);
    }

    public async Task<Result<List<UbicacionAlmacen>>> GetList(
        Expression<Func<UbicacionAlmacen, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.UbicacionesAlmacen
            .AsNoTracking()
            .Where(criterio)
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("UbicacionAlmacen.Eliminar", resultado.Mensaje));
    }
}
