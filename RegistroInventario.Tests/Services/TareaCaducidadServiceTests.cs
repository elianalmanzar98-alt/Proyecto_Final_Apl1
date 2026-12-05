using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class TareaCaducidadServiceTests
{
    [Fact]
    public async Task GuardarAlternarConsultarBuscarYEliminarAsync_AdministraTareaYSoftDelete()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new TareaCaducidadService(database.Factory);
        var tarea = new TareaCaducidad
        {
            Titulo = " Revisar lote de prueba ",
            FechaProgramada = new DateTime(2026, 11, 12),
            Prioridad = "Alta",
            ProductoId = 1
        };

        Assert.True((await service.GuardarAsync(tarea)).Exito);
        Assert.False(tarea.Eliminado);
        Assert.Single(await service.ConsultarAsync(
            filtro: "lote de prueba",
            prioridad: "Alta",
            soloCompletadas: false,
            productoId: 1));
        Assert.Equal(tarea.TareaCaducidadId, (await service.BuscarPorIdAsync(tarea.TareaCaducidadId))?.TareaCaducidadId);

        tarea.Titulo = "Tarea actualizada";
        Assert.True((await service.GuardarAsync(tarea)).Exito);
        Assert.True((await service.AlternarCompletadaAsync(tarea.TareaCaducidadId)).Exito);
        Assert.True((await service.BuscarPorIdAsync(tarea.TareaCaducidadId))?.Completada);

        Assert.True((await service.EliminarAsync(tarea.TareaCaducidadId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(tarea.TareaCaducidadId));
        Assert.DoesNotContain(await service.ConsultarAsync(), item => item.TareaCaducidadId == tarea.TareaCaducidadId);
    }

    [Fact]
    public async Task GuardarAsync_RechazaTituloVacio()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new TareaCaducidadService(database.Factory);

        var resultado = await service.GuardarAsync(new TareaCaducidad { Titulo = " " });

        Assert.False(resultado.Exito);
        Assert.Contains("obligatorio", resultado.Mensaje);
    }
}
