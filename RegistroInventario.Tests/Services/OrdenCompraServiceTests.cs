using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class OrdenCompraServiceTests
{
    [Fact]
    public async Task GuardarLiquidarConsultarYEliminarAsync_ActualizaInventarioAlLiquidar()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new OrdenCompraService(database.Factory, new RecordingStockActualizadoNotifier());
        var orden = CrearOrden("OC-PRUEBA", "Pendiente", 2);

        var guardada = await service.GuardarAsync(orden);
        var creada = Assert.Single(await service.ConsultarAsync(
            filtro: "OC-PRUEBA",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30)));

        Assert.True(guardada.Exito);
        Assert.Equal(1, (await service.BuscarPorIdAsync(creada.OrdenCompraId))?.Detalles.Count);
        Assert.Equal(45, await StockAsync(database));

        creada.Detalles[0].Cantidad = 3;
        Assert.True((await service.GuardarAsync(creada)).Exito);
        Assert.True((await service.LiquidarAsync(creada.OrdenCompraId, " Operador ")).Exito);
        Assert.Equal(48, await StockAsync(database));
        Assert.False((await service.EliminarAsync(creada.OrdenCompraId)).Exito);

        var movimiento = await service.ConsultarAsync(estado: "Liquidada", proveedorId: 1);
        Assert.Contains(movimiento, item => item.OrdenCompraId == creada.OrdenCompraId);
    }

    [Fact]
    public async Task GuardarAsync_RechazaOrdenSinDetalles()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new OrdenCompraService(database.Factory, new RecordingStockActualizadoNotifier());
        var orden = CrearOrden("OC-SIN-DETALLE", "Pendiente", 1);
        orden.Detalles.Clear();

        var resultado = await service.GuardarAsync(orden);

        Assert.False(resultado.Exito);
        Assert.Contains("detalle", resultado.Mensaje, StringComparison.OrdinalIgnoreCase);
    }

    private static OrdenCompra CrearOrden(string numero, string estado, int cantidad) => new()
    {
        NumeroOrden = numero,
        FechaOrden = new DateTime(2026, 11, 12),
        Estado = estado,
        Responsable = "Operador",
        ProveedorId = 1,
        Detalles = [new OrdenCompraDetalle { ProductoId = 1, Cantidad = cantidad, CostoUnitario = 20 }]
    };

    private static async Task<int> StockAsync(SqliteTestDatabase database)
    {
        await using var context = database.CreateContext();
        return (await context.Productos.FindAsync(1))!.StockActual;
    }
}
