using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class NotaDespachoServiceTests
{
    [Fact]
    public async Task GuardarConsultarActualizarYEliminarAsync_MantieneExistencias()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new NotaDespachoService(database.Factory, new RecordingStockActualizadoNotifier());
        var nota = CrearNota("ND-PRUEBA", 3);

        var creacion = await service.GuardarAsync(nota);
        var creada = Assert.Single(await service.ConsultarAsync(
            filtro: "ND-PRUEBA",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30)));

        Assert.True(creacion.Exito);
        Assert.Equal(42, await StockAsync(database));

        creada.Detalles[0].Cantidad = 4;
        var actualizacion = await service.GuardarAsync(creada);
        var recuperada = await service.BuscarPorIdAsync(creada.NotaDespachoId);

        Assert.True(actualizacion.Exito);
        Assert.Equal(4, recuperada?.Detalles[0].Cantidad);
        Assert.Equal(41, await StockAsync(database));

        var eliminacion = await service.EliminarAsync(creada.NotaDespachoId);

        Assert.True(eliminacion.Exito);
        Assert.Null(await service.BuscarPorIdAsync(creada.NotaDespachoId));
        Assert.Equal(45, await StockAsync(database));
    }

    [Fact]
    public async Task GuardarAsync_RechazaDetallesSinCantidadPositiva()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new NotaDespachoService(database.Factory, new RecordingStockActualizadoNotifier());
        var nota = CrearNota("ND-INVALIDA", 0);

        var resultado = await service.GuardarAsync(nota);

        Assert.False(resultado.Exito);
        Assert.Contains("cantidad", resultado.Mensaje, StringComparison.OrdinalIgnoreCase);
    }

    private static NotaDespacho CrearNota(string numero, int cantidad) => new()
    {
        NumeroNota = numero,
        FechaEmision = new DateTime(2026, 11, 12),
        DireccionEntrega = "Almacén",
        RecibidoPor = "Recepción",
        EncargadoDespacho = "Operador",
        Detalles = [new NotaDespachoDetalle { ProductoId = 1, Cantidad = cantidad, PrecioUnitario = 50 }]
    };

    private static async Task<int> StockAsync(SqliteTestDatabase database)
    {
        await using var context = database.CreateContext();
        return (await context.Productos.FindAsync(1))!.StockActual;
    }
}
