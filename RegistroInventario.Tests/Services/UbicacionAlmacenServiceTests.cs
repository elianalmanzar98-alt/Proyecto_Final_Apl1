using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class UbicacionAlmacenServiceTests
{
    [Fact]
    public async Task GuardarConsultarBuscarActualizarYEliminarAsync_FiltraPorOcupacionYFecha()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new UbicacionAlmacenService(database.Factory);
        var ubicacion = new UbicacionAlmacen
        {
            Codigo = " ub-prueba ",
            Zona = " Pasillo de prueba ",
            CapacidadMaxima = 12,
            FechaCreacion = new DateTime(2026, 11, 12),
            Ocupada = false
        };

        Assert.True((await service.GuardarAsync(ubicacion)).Exito);
        Assert.Equal("UB-PRUEBA", ubicacion.Codigo);
        Assert.Equal(ubicacion.UbicacionAlmacenId, (await service.BuscarPorIdAsync(ubicacion.UbicacionAlmacenId))?.UbicacionAlmacenId);
        Assert.Single(await service.ConsultarAsync(
            filtro: "Pasillo de prueba",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30),
            soloOcupadas: false));

        ubicacion.Zona = "Zona actualizada";
        ubicacion.Ocupada = true;
        Assert.True((await service.GuardarAsync(ubicacion)).Exito);
        Assert.Equal("Zona actualizada", (await service.BuscarPorIdAsync(ubicacion.UbicacionAlmacenId))?.Zona);

        Assert.True((await service.EliminarAsync(ubicacion.UbicacionAlmacenId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(ubicacion.UbicacionAlmacenId));
    }

    [Fact]
    public async Task GuardarAsync_RechazaCodigoDuplicadoYCapacidadNoValida()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new UbicacionAlmacenService(database.Factory);

        Assert.False((await service.GuardarAsync(new UbicacionAlmacen
        {
            Codigo = "AL-01",
            Zona = "Duplicada",
            CapacidadMaxima = 10
        })).Exito);

        Assert.False((await service.GuardarAsync(new UbicacionAlmacen
        {
            Codigo = "UB-INVALIDA",
            Zona = "Prueba",
            CapacidadMaxima = 0
        })).Exito);
    }
}
