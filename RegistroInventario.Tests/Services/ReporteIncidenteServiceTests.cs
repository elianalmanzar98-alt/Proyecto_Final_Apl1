using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class ReporteIncidenteServiceTests
{
    [Fact]
    public async Task GuardarConsultarBuscarActualizarYEliminarAsync_FiltraPorProductoYFecha()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new ReporteIncidenteService(database.Factory);
        var reporte = CrearReporte();

        Assert.True((await service.GuardarAsync(reporte)).Exito);
        Assert.Equal("GUIA-PRUEBA", reporte.NumeroGuia);
        Assert.Equal("/images/incidente-default.png", reporte.EvidenciaImagenUrl);
        Assert.Equal(reporte.ReporteIncidenteId, (await service.BuscarPorIdAsync(reporte.ReporteIncidenteId))?.ReporteIncidenteId);
        Assert.Single(await service.ConsultarAsync(
            productoId: 1,
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30)));

        var editado = await service.BuscarPorIdAsync(reporte.ReporteIncidenteId);
        editado!.DescripcionProblema = "Descripción actualizada";
        Assert.True((await service.GuardarAsync(editado)).Exito);
        Assert.Equal("Descripción actualizada", (await service.BuscarPorIdAsync(reporte.ReporteIncidenteId))?.DescripcionProblema);

        Assert.True((await service.EliminarAsync(reporte.ReporteIncidenteId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(reporte.ReporteIncidenteId));
    }

    [Fact]
    public async Task GuardarAsync_RechazaCantidadFaltanteMayorAlTotal()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new ReporteIncidenteService(database.Factory);
        var reporte = CrearReporte();
        reporte.CantidadFaltante = reporte.CantidadProducto + 1;

        var resultado = await service.GuardarAsync(reporte);

        Assert.False(resultado.Exito);
        Assert.Contains("No puede superar", resultado.Mensaje);
    }

    private static ReporteIncidente CrearReporte() => new()
    {
        NumeroGuia = " guia-prueba ",
        FechaIncidente = new DateTime(2026, 11, 12),
        CantidadProducto = 5,
        CantidadFaltante = 1,
        DescripcionProblema = "  Problema de prueba ",
        CreadoPor = " Usuario ",
        ProductoId = 1
    };
}
