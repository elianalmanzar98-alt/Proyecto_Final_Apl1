using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class FinanzasServiceTests
{
    [Fact]
    public async Task ObtenerResumenAsync_CalculaCapitalVentasBajasYMargenPorPeriodo()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new FinanzasService(database.Factory);

        var resumen = await service.ObtenerResumenAsync(
            new DateTime(2026, 10, 10),
            new DateTime(2026, 10, 12));

        Assert.Equal(128100m, resumen.ValorInventarioActual);
        Assert.Equal(3750m, resumen.TotalDespachado);
        Assert.Equal(2400m, resumen.CostoDespachado);
        Assert.Equal(960m, resumen.PerdidasPorBajas);
        Assert.Equal(1350m, resumen.GananciaBruta);
        Assert.Equal(390m, resumen.GananciaNeta);

        var producto = Assert.Single(resumen.RentabilidadProductos);
        Assert.Equal("5678-RB", producto.Codigo);
        Assert.Equal(5, producto.UnidadesSalidas);
        Assert.Equal(480m, producto.Costo);
        Assert.Equal(750m, producto.PrecioVenta);
        Assert.Equal(36m, producto.MargenPorcentual);
        Assert.Equal(1350m, producto.Ganancia);

        var categoria = Assert.Single(resumen.RentabilidadCategorias);
        Assert.Equal("Rones y Destilados", categoria.Categoria);
        Assert.Equal(36m, categoria.MargenPorcentual);
    }

    [Fact]
    public async Task ObtenerResumenAsync_RechazaRangoDeFechasInvertido()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new FinanzasService(database.Factory);

        await Assert.ThrowsAsync<ArgumentException>(() => service.ObtenerResumenAsync(
            new DateTime(2026, 10, 12),
            new DateTime(2026, 10, 10)));
    }
}
