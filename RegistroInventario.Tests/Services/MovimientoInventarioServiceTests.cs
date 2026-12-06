using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class MovimientoInventarioServiceTests
{
    [Fact]
    public async Task ConsultarAsync_AplicaTipoProductoYFechasYBuscarPorId()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new MovimientoInventarioService(database.Factory);

        var resultado = await service.ConsultarAsync(
            tipoMovimiento: "Entrada",
            productoId: 1,
            fechaDesde: new DateTime(2026, 10, 5),
            fechaHasta: new DateTime(2026, 10, 5));

        var movimiento = Assert.Single(resultado);
        Assert.Equal(1, movimiento.MovimientoInventarioId);
        Assert.Equal("Entrada", movimiento.TipoMovimiento);
        Assert.Equal(movimiento.MovimientoInventarioId, (await service.BuscarPorIdAsync(1))?.MovimientoInventarioId);
        Assert.Empty(await service.ConsultarAsync(fechaDesde: new DateTime(2026, 11, 1)));
    }
}
