using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class InformeBajaServiceTests
{
    [Fact]
    public async Task GuardarConsultarBuscarYEliminarAsync_AdministraStockYFiltraPorFecha()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var notifier = new RecordingStockActualizadoNotifier();
        var service = new InformeBajaService(database.Factory, notifier);
        var informe = new InformeBaja
        {
            NumeroInforme = " baj-prueba ",
            FechaBaja = new DateTime(2026, 11, 12),
            Motivo = " Dañado ",
            CantidadAfectada = 3,
            Responsable = " Operador ",
            ProductoId = 1
        };

        var guardado = await service.GuardarAsync(informe);
        var recuperado = await service.BuscarPorIdAsync(informe.InformeBajaId);
        var filtrados = await service.ConsultarAsync(
            motivo: "Dañado",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30));

        Assert.True(guardado.Exito);
        Assert.Equal("BAJ-PRUEBA", recuperado?.NumeroInforme);
        Assert.Equal(42, (await service.BuscarPorIdAsync(1))?.Producto?.StockActual);
        Assert.Contains(filtrados, item => item.InformeBajaId == informe.InformeBajaId);
        Assert.Single(notifier.Actualizaciones);

        var eliminado = await service.EliminarAsync(informe.InformeBajaId);

        Assert.True(eliminado.Exito);
        Assert.Null(await service.BuscarPorIdAsync(informe.InformeBajaId));
        Assert.Equal(45, (await service.BuscarPorIdAsync(1))?.Producto?.StockActual);
    }

    [Fact]
    public async Task GuardarAsync_RechazaCantidadMayorAlStock()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new InformeBajaService(database.Factory, new RecordingStockActualizadoNotifier());

        var resultado = await service.GuardarAsync(new InformeBaja
        {
            NumeroInforme = "BAJ-SIN-STOCK",
            Motivo = "Dañado",
            CantidadAfectada = 1000,
            Responsable = "Operador",
            ProductoId = 1
        });

        Assert.False(resultado.Exito);
        Assert.Contains("Stock insuficiente", resultado.Mensaje);
    }
}
