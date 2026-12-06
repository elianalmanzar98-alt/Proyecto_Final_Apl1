using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Shared.Contracts;

namespace RegistroInventario.Services;

public sealed class FinanzasService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<ResumenFinancieroDto> ObtenerResumenAsync(
        DateTime desde,
        DateTime hasta,
        CancellationToken cancellationToken = default)
    {
        var inicio = desde.Date;
        var finExclusivo = hasta.Date.AddDays(1);
        if (inicio >= finExclusivo)
            throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.", nameof(desde));

        await using var context = await dbFactory.CreateDbContextAsync(cancellationToken);

        var productosEnStock = await context.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo && !producto.Eliminado)
            .Select(producto => new { producto.StockActual, producto.PrecioCompra })
            .ToListAsync(cancellationToken);

        var valorInventarioActual = productosEnStock.Sum(producto =>
            producto.StockActual * producto.PrecioCompra);

        var detallesDespachados = await context.NotaDespachoDetalles
            .AsNoTracking()
            .Where(detalle =>
                detalle.NotaDespacho != null &&
                !detalle.NotaDespacho.Eliminado &&
                detalle.NotaDespacho.FechaEmision >= inicio &&
                detalle.NotaDespacho.FechaEmision < finExclusivo &&
                detalle.Producto != null)
            .Select(detalle => new
            {
                detalle.ProductoId,
                detalle.Producto!.Codigo,
                detalle.Producto.Nombre,
                detalle.Producto.CategoriaId,
                Categoria = detalle.Producto.Categoria == null
                    ? "Sin categoría"
                    : detalle.Producto.Categoria.Nombre,
                detalle.Cantidad,
                PrecioVenta = detalle.PrecioUnitario,
                detalle.Producto.PrecioCompra
            })
            .ToListAsync(cancellationToken);

        var bajas = await context.InformesBaja
            .AsNoTracking()
            .Where(baja =>
                !baja.Eliminado &&
                baja.FechaBaja >= inicio &&
                baja.FechaBaja < finExclusivo &&
                baja.Producto != null)
            .Select(baja => new
            {
                baja.CantidadAfectada,
                baja.Producto!.PrecioCompra
            })
            .ToListAsync(cancellationToken);

        var totalDespachado = detallesDespachados.Sum(detalle =>
            detalle.Cantidad * detalle.PrecioVenta);
        var costoDespachado = detallesDespachados.Sum(detalle =>
            detalle.Cantidad * detalle.PrecioCompra);
        var perdidasPorBajas = bajas.Sum(baja =>
            baja.CantidadAfectada * baja.PrecioCompra);
        var gananciaBruta = totalDespachado - costoDespachado;
        var gananciaNeta = gananciaBruta - perdidasPorBajas;

        var rentabilidadProductos = detallesDespachados
            .GroupBy(detalle => new
            {
                detalle.ProductoId,
                detalle.Codigo,
                detalle.Nombre,
                detalle.Categoria
            })
            .Select(grupo =>
            {
                var unidades = grupo.Sum(detalle => (long)detalle.Cantidad);
                var ingresos = grupo.Sum(detalle => detalle.Cantidad * detalle.PrecioVenta);
                var costos = grupo.Sum(detalle => detalle.Cantidad * detalle.PrecioCompra);
                var ganancia = ingresos - costos;

                return new RentabilidadProductoDto(
                    grupo.Key.ProductoId,
                    grupo.Key.Codigo,
                    grupo.Key.Nombre,
                    grupo.Key.Categoria,
                    unidades == 0 ? 0 : costos / unidades,
                    unidades == 0 ? 0 : ingresos / unidades,
                    CalcularMargen(ingresos, ganancia),
                    unidades,
                    ingresos,
                    ganancia);
            })
            .OrderByDescending(producto => producto.Ganancia)
            .ThenBy(producto => producto.Nombre)
            .ToList();

        var rentabilidadCategorias = detallesDespachados
            .GroupBy(detalle => detalle.Categoria)
            .Select(grupo =>
            {
                var ingresos = grupo.Sum(detalle => detalle.Cantidad * detalle.PrecioVenta);
                var costos = grupo.Sum(detalle => detalle.Cantidad * detalle.PrecioCompra);
                var ganancia = ingresos - costos;

                return new RentabilidadCategoriaDto(
                    grupo.Key,
                    ingresos,
                    costos,
                    ganancia,
                    CalcularMargen(ingresos, ganancia));
            })
            .OrderByDescending(categoria => categoria.Ingresos)
            .ThenBy(categoria => categoria.Categoria)
            .ToList();

        return new ResumenFinancieroDto(
            valorInventarioActual,
            totalDespachado,
            costoDespachado,
            perdidasPorBajas,
            gananciaBruta,
            gananciaNeta,
            rentabilidadProductos,
            rentabilidadCategorias);
    }

    private static decimal CalcularMargen(decimal ingresos, decimal ganancia) =>
        ingresos == 0
            ? 0
            : Math.Round(ganancia / ingresos * 100m, 2, MidpointRounding.AwayFromZero);
}
