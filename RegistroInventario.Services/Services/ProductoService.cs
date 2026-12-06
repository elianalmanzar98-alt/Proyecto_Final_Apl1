
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Services.Notifications;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Services;

public class ProductoService(
    IDbContextFactory<AppDbContext> dbFactory,
    IStockActualizadoNotifier stockNotifier
) : IServiceResult<Producto, int>
{
    public async Task<List<Producto>> ConsultarAsync(
        string? filtro = null,
        int? categoriaId = null,
        int? proveedorId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        bool? soloActivos = null,
        bool? soloBajoStock = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Include(p => p.UbicacionAlmacen)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(p => p.Codigo.ToLower().Contains(texto) ||
                                     p.Nombre.ToLower().Contains(texto));
        }

        if (categoriaId.HasValue && categoriaId.Value > 0)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (proveedorId.HasValue && proveedorId.Value > 0)
            query = query.Where(p => p.ProveedorId == proveedorId.Value);

        if (soloActivos.HasValue)
            query = query.Where(p => p.Activo == soloActivos.Value);

        if (soloBajoStock == true)
            query = query.Where(p => p.StockActual <= p.StockMinimo);

        if (fechaDesde.HasValue)
            query = query.Where(p => p.FechaIngreso.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(p => p.FechaIngreso.Date <= fechaHasta.Value.Date);

        return await query.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Producto?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Include(p => p.UbicacionAlmacen)
            .FirstOrDefaultAsync(p => p.ProductoId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(Producto producto)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(producto.Codigo))
            return (false, "Producto - Código: El código del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(producto.Nombre))
            return (false, "Producto - Nombre: El nombre del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(producto.UnidadMedida))
            return (false, "Producto - Unidad de medida: Es obligatoria.");

        if (producto.PrecioCompra <= 0)
            return (false, "Producto - Precio de compra: Debe ser mayor que 0.");

        if (producto.PrecioVenta <= 0)
            return (false, "Producto - Precio de venta: Debe ser mayor que 0.");

        if (producto.StockActual < 0 || producto.StockMinimo < 0)
            return (false, "Producto - Stock: El stock actual y mínimo no pueden ser negativos.");

        if (producto.CategoriaId <= 0 || !await context.Categorias.AnyAsync(c => c.CategoriaId == producto.CategoriaId))
            return (false, "Producto - Categoría: Seleccione una categoría válida.");

        if (producto.ProveedorId <= 0 || !await context.Proveedores.AnyAsync(p => p.ProveedorId == producto.ProveedorId))
            return (false, "Producto - Proveedor: Seleccione un proveedor válido.");

        if (producto.UbicacionAlmacenId.HasValue && producto.UbicacionAlmacenId.Value > 0 &&
            !await context.UbicacionesAlmacen.AnyAsync(u => u.UbicacionAlmacenId == producto.UbicacionAlmacenId.Value))
            return (false, "Producto - Ubicación: La ubicación de almacén seleccionada no existe.");

        var codigoLimpio = producto.Codigo.Trim().ToUpper();
        var duplicado = await context.Productos
            .AnyAsync(p => p.ProductoId != producto.ProductoId && p.Codigo.ToUpper() == codigoLimpio);

        if (duplicado)
            return (false, "Producto - Código: Ya existe un producto con ese código.");

        producto.Codigo = codigoLimpio;
        producto.Nombre = producto.Nombre.Trim();
        producto.UnidadMedida = producto.UnidadMedida.Trim();
        producto.ImagenUrl = string.IsNullOrWhiteSpace(producto.ImagenUrl) ? null : producto.ImagenUrl.Trim();

        if (producto.UbicacionAlmacenId == 0)
            producto.UbicacionAlmacenId = null;

        if (producto.ProductoId == 0)
        {
            context.Productos.Add(producto);
            await context.SaveChangesAsync();
            await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, [producto.ProductoId]);

            return (true, "Producto registrado correctamente.");
        }

        var existente = await context.Productos.FindAsync(producto.ProductoId);

        if (existente is null)
            return (false, "Producto: No se encontró el registro a modificar.");

        var stockAnterior = existente.StockActual;

        existente.Codigo = producto.Codigo;
        existente.Nombre = producto.Nombre;
        existente.UnidadMedida = producto.UnidadMedida;
        existente.PrecioCompra = producto.PrecioCompra;
        existente.PrecioVenta = producto.PrecioVenta;
        existente.StockActual = producto.StockActual;
        existente.StockMinimo = producto.StockMinimo;
        existente.FechaVencimiento = producto.FechaVencimiento;
        existente.FechaIngreso = producto.FechaIngreso;
        existente.ImagenUrl = producto.ImagenUrl;
        existente.Activo = producto.Activo;
        existente.CategoriaId = producto.CategoriaId;
        existente.ProveedorId = producto.ProveedorId;
        existente.UbicacionAlmacenId = producto.UbicacionAlmacenId;

        await context.SaveChangesAsync();

        if (existente.StockActual != stockAnterior)
            await StockActualizadoPublisher.PublicarAsync(context, stockNotifier, [existente.ProductoId]);

        return (true, "Producto modificado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var producto = await context.Productos.FindAsync(id);

        if (producto is null)
            return (false, "Producto: No se encontró el registro a eliminar.");

        var tieneRelaciones =
            await context.OrdenCompraDetalles.AnyAsync(d => d.ProductoId == id) ||
            await context.NotaDespachoDetalles.AnyAsync(d => d.ProductoId == id) ||
            await context.InformesBaja.AnyAsync(b => b.ProductoId == id) ||
            await context.ReportesIncidentes.AnyAsync(r => r.ProductoId == id) ||
            await context.MovimientosInventario.AnyAsync(m => m.ProductoId == id);

        if (tieneRelaciones)
        {
            producto.Activo = false;
            await context.SaveChangesAsync();

            return (true, "Producto desactivado (eliminación lógica) porque tiene movimientos o documentos asociados.");
        }

        context.Productos.Remove(producto);
        await context.SaveChangesAsync();

        return (true, "Producto eliminado correctamente.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(Producto producto)
    {
        var resultado = await GuardarAsync(producto);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("Producto.ErrorGuardar", resultado.Mensaje));
    }

    public async Task<Result<Producto?>> Buscar(int id)
    {
        var producto = await BuscarPorIdAsync(id);

        return producto;
    }

    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("Producto.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<Producto>>> GetList(
        Expression<Func<Producto, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.Productos
            .Where(criterio)
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Proveedor)
            .Include(p => p.UbicacionAlmacen)
            .ToListAsync();
    }
}
