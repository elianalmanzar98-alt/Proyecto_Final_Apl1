
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;

namespace RegistroInventario.Services;

public class ProveedorService(
    IDbContextFactory<AppDbContext> dbFactory
) : IServiceResult<Proveedor, int>
{
    public async Task<List<Proveedor>> ConsultarAsync(
        string? filtro = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        bool? soloActivos = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.Proveedores.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(p => p.Nombre.ToLower().Contains(texto) ||
                                     (p.Rnc != null && p.Rnc.ToLower().Contains(texto)) ||
                                     (p.Telefono != null && p.Telefono.ToLower().Contains(texto)) ||
                                     (p.Correo != null && p.Correo.ToLower().Contains(texto)));
        }

        if (soloActivos.HasValue)
            query = query.Where(p => p.Activo == soloActivos.Value);

        if (fechaDesde.HasValue)
            query = query.Where(p => p.FechaRegistro.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(p => p.FechaRegistro.Date <= fechaHasta.Value.Date);

        return await query.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Proveedor?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.ProveedorId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(Proveedor proveedor)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            return (false, "Proveedor - Nombre: La razón social o nombre es obligatorio.");

        if (!string.IsNullOrWhiteSpace(proveedor.Rnc))
        {
            var rncLimpio = proveedor.Rnc.Trim();
            var rncDuplicado = await context.Proveedores
                .AnyAsync(p => p.ProveedorId != proveedor.ProveedorId &&
                               p.Rnc != null && p.Rnc.ToLower() == rncLimpio.ToLower());
            if (rncDuplicado)
                return (false, "Proveedor - RNC: Ya existe un proveedor registrado con ese RNC.");
        }

        proveedor.Nombre = proveedor.Nombre.Trim();
        proveedor.Rnc = string.IsNullOrWhiteSpace(proveedor.Rnc) ? null : proveedor.Rnc.Trim();
        proveedor.Telefono = string.IsNullOrWhiteSpace(proveedor.Telefono) ? null : proveedor.Telefono.Trim();
        proveedor.Correo = string.IsNullOrWhiteSpace(proveedor.Correo) ? null : proveedor.Correo.Trim();
        proveedor.Direccion = string.IsNullOrWhiteSpace(proveedor.Direccion) ? null : proveedor.Direccion.Trim();

        if (proveedor.ProveedorId == 0)
        {
            context.Proveedores.Add(proveedor);
            await context.SaveChangesAsync();
            return (true, "Proveedor registrado correctamente.");
        }

        var existente = await context.Proveedores.FindAsync(proveedor.ProveedorId);
        if (existente is null)
            return (false, "Proveedor: No se encontró el registro a modificar.");

        existente.Nombre = proveedor.Nombre;
        existente.Rnc = proveedor.Rnc;
        existente.Telefono = proveedor.Telefono;
        existente.Correo = proveedor.Correo;
        existente.Direccion = proveedor.Direccion;
        existente.FechaRegistro = proveedor.FechaRegistro;
        existente.Activo = proveedor.Activo;

        await context.SaveChangesAsync();
        return (true, "Proveedor modificado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var proveedor = await context.Proveedores
            .Include(p => p.Productos)
            .Include(p => p.OrdenesCompra)
            .FirstOrDefaultAsync(p => p.ProveedorId == id);

        if (proveedor is null)
            return (false, "Proveedor: No se encontró el registro a eliminar.");

        if (proveedor.Productos.Count > 0 || proveedor.OrdenesCompra.Count > 0)
            return (false, "Proveedor: No se puede eliminar porque tiene productos u órdenes de compra asociados.");

        context.Proveedores.Remove(proveedor);
        await context.SaveChangesAsync();
        return (true, "Proveedor eliminado correctamente.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(Proveedor proveedor)
    {
        var resultado = await GuardarAsync(proveedor);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("Proveedor.ErrorGuardar", resultado.Mensaje));
    }


    public async Task<Result<Proveedor?>> Buscar(int id)
    {
        return await BuscarPorIdAsync(id);
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("Proveedor.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<Proveedor>>> GetList(
        Expression<Func<Proveedor, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Proveedores
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
