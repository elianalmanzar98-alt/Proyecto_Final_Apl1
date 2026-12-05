
using System.Linq.Expressions;
using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;

namespace RegistroInventario.Services;

public class ReporteIncidenteService(
    IDbContextFactory<AppDbContext> dbFactory
) : IServiceResult<ReporteIncidente, int>
{
    public async Task<List<ReporteIncidente>> ConsultarAsync(
        string? filtro = null,
        int? productoId = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var query = context.ReportesIncidentes
            .AsNoTracking()
            .Include(r => r.Producto)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(r => r.NumeroGuia.ToLower().Contains(texto) ||
                                     r.DescripcionProblema.ToLower().Contains(texto) ||
                                     r.CreadoPor.ToLower().Contains(texto) ||
                                     (r.Producto != null && (r.Producto.Nombre.ToLower().Contains(texto) || r.Producto.Codigo.ToLower().Contains(texto))));
        }

        if (productoId.HasValue && productoId.Value > 0)
            query = query.Where(r => r.ProductoId == productoId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(r => r.FechaIncidente.Date >= fechaDesde.Value.Date);

        if (fechaHasta.HasValue)
            query = query.Where(r => r.FechaIncidente.Date <= fechaHasta.Value.Date);

        return await query.OrderByDescending(r => r.FechaIncidente)
            .ThenByDescending(r => r.ReporteIncidenteId)
            .ToListAsync();
    }

    public async Task<ReporteIncidente?> BuscarPorIdAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.ReportesIncidentes
            .AsNoTracking()
            .Include(r => r.Producto)
            .FirstOrDefaultAsync(r => r.ReporteIncidenteId == id);
    }

    public async Task<(bool Exito, string Mensaje)> GuardarAsync(ReporteIncidente reporte)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(reporte.NumeroGuia))
            return (false, "Reporte de Incidente - Número de guía: El número de guía es obligatorio.");

        if (reporte.CantidadProducto <= 0)
            return (false, "Reporte de Incidente - Cantidad de producto: Debe ser mayor que 0.");

        if (reporte.CantidadFaltante < 0)
            return (false, "Reporte de Incidente - Cantidad faltante: No puede ser negativa.");

        if (reporte.CantidadFaltante > reporte.CantidadProducto)
            return (false, "Reporte de Incidente - Cantidad faltante: No puede superar la cantidad total involucrada.");

        if (string.IsNullOrWhiteSpace(reporte.DescripcionProblema))
            return (false, "Reporte de Incidente - Descripción del problema: Es obligatoria.");

        if (string.IsNullOrWhiteSpace(reporte.CreadoPor))
            return (false, "Reporte de Incidente - Creado por: Indique quién registra el reporte.");

        if (!await context.Productos.AnyAsync(p => p.ProductoId == reporte.ProductoId))
            return (false, "Reporte de Incidente - Producto: Seleccione un producto válido.");

        reporte.NumeroGuia = reporte.NumeroGuia.Trim().ToUpper();
        reporte.DescripcionProblema = reporte.DescripcionProblema.Trim();
        reporte.CreadoPor = reporte.CreadoPor.Trim();
        reporte.EvidenciaImagenUrl = string.IsNullOrWhiteSpace(reporte.EvidenciaImagenUrl)
            ? "/images/incidente-default.png"
            : reporte.EvidenciaImagenUrl.Trim();

        if (reporte.ReporteIncidenteId == 0)
        {
            context.ReportesIncidentes.Add(reporte);
            await context.SaveChangesAsync();
            return (true, "Reporte de incidente registrado correctamente.");
        }

        var existente = await context.ReportesIncidentes.FindAsync(reporte.ReporteIncidenteId);
        if (existente is null)
            return (false, "Reporte de Incidente: No se encontró el registro a modificar.");

        existente.NumeroGuia = reporte.NumeroGuia;
        existente.FechaIncidente = reporte.FechaIncidente;
        existente.CantidadProducto = reporte.CantidadProducto;
        existente.CantidadFaltante = reporte.CantidadFaltante;
        existente.DescripcionProblema = reporte.DescripcionProblema;
        existente.CreadoPor = reporte.CreadoPor;
        existente.EvidenciaImagenUrl = reporte.EvidenciaImagenUrl;
        existente.ProductoId = reporte.ProductoId;

        await context.SaveChangesAsync();
        return (true, "Reporte de incidente modificado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        var reporte = await context.ReportesIncidentes.FindAsync(id);
        if (reporte is null)
            return (false, "Reporte de Incidente: No se encontró el registro a eliminar.");

        context.ReportesIncidentes.Remove(reporte);
        await context.SaveChangesAsync();
        return (true, "Reporte de incidente eliminado correctamente.");
    }

    // Métodos requeridos por IServiceResult

    public async Task<Result> Guardar(ReporteIncidente reporte)
    {
        var resultado = await GuardarAsync(reporte);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("ReporteIncidente.ErrorGuardar", resultado.Mensaje));
    }


    public async Task<Result<ReporteIncidente?>> Buscar(int id)
    {
        return await BuscarPorIdAsync(id);
    }


    public async Task<Result> Eliminar(int id)
    {
        var resultado = await EliminarAsync(id);

        return resultado.Exito
            ? Result.Success(true)
            : Result.Failure(new Error("ReporteIncidente.ErrorEliminar", resultado.Mensaje));
    }

    public async Task<Result<List<ReporteIncidente>>> GetList(
        Expression<Func<ReporteIncidente, bool>> criterio)
    {
        await using var context = await dbFactory.CreateDbContextAsync();

        return await context.ReportesIncidentes
            .Where(criterio)
            .AsNoTracking()
            .Include(r => r.Producto)
            .ToListAsync();
    }
}
