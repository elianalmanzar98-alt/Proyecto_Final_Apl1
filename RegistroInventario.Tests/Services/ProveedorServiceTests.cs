using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class ProveedorServiceTests
{
    [Fact]
    public async Task GuardarConsultarBuscarActualizarYEliminarAsync_AplicaFiltrosYNormalizaDatos()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new ProveedorService(database.Factory);
        var proveedor = new Proveedor
        {
            Nombre = "  Proveedor nuevo ",
            Rnc = "  RNC-PRUEBA ",
            Correo = "  prueba@ejemplo.com ",
            FechaRegistro = new DateTime(2026, 11, 12)
        };

        Assert.True((await service.GuardarAsync(proveedor)).Exito);
        Assert.Equal("Proveedor nuevo", proveedor.Nombre);
        Assert.Equal(proveedor.ProveedorId, (await service.BuscarPorIdAsync(proveedor.ProveedorId))?.ProveedorId);
        Assert.Single(await service.ConsultarAsync(
            filtro: "RNC-PRUEBA",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30),
            soloActivos: true));

        proveedor.Nombre = "Proveedor editado";
        proveedor.Activo = false;
        Assert.True((await service.GuardarAsync(proveedor)).Exito);
        Assert.Equal("Proveedor editado", (await service.BuscarPorIdAsync(proveedor.ProveedorId))?.Nombre);
        Assert.Empty(await service.ConsultarAsync(soloActivos: false, filtro: "No existente"));

        Assert.True((await service.EliminarAsync(proveedor.ProveedorId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(proveedor.ProveedorId));
    }

    [Fact]
    public async Task GuardarAsync_RechazaNombreVacioYRncDuplicado()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new ProveedorService(database.Factory);

        Assert.False((await service.GuardarAsync(new Proveedor())).Exito);
        Assert.False((await service.GuardarAsync(new Proveedor
        {
            Nombre = "Duplicado",
            Rnc = "131-45892-1"
        })).Exito);
    }
}
