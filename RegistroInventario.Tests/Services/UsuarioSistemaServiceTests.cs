using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class UsuarioSistemaServiceTests
{
    [Fact]
    public async Task RegistrarAutenticarConsultarActualizarYEliminarAsync_AplicaNormalizacionYFiltros()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new UsuarioSistemaService(database.Factory);
        var usuario = new UsuarioSistema
        {
            NombreCompleto = " Usuario de prueba ",
            NombreUsuario = " Usuario.Prueba ",
            Clave = "clave123",
            FechaCreacion = new DateTime(2026, 11, 12)
        };

        Assert.True((await service.RegistrarAsync(usuario)).Exito);
        Assert.Equal("Almacenista", usuario.Rol);
        Assert.Equal("usuario.prueba", usuario.NombreUsuario);
        Assert.NotNull(await service.AutenticarAsync(" USUARIO.PRUEBA ", "clave123"));
        Assert.Equal(usuario.UsuarioSistemaId, (await service.BuscarPorIdAsync(usuario.UsuarioSistemaId))?.UsuarioSistemaId);
        Assert.Single(await service.ConsultarAsync(
            filtro: "usuario de prueba",
            rol: "Almacenista",
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30),
            soloActivos: true));

        usuario.NombreCompleto = "Usuario actualizado";
        usuario.Rol = "Consulta";
        Assert.True((await service.GuardarAsync(usuario)).Exito);
        Assert.Equal("Consulta", (await service.BuscarPorIdAsync(usuario.UsuarioSistemaId))?.Rol);

        Assert.True((await service.EliminarAsync(usuario.UsuarioSistemaId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(usuario.UsuarioSistemaId));
        Assert.Null(await service.AutenticarAsync("usuario.prueba", "clave123"));
    }

    [Fact]
    public async Task RegistrarAsync_RechazaClaveDemasiadoCortaYNombreDuplicado()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new UsuarioSistemaService(database.Factory);

        Assert.False((await service.RegistrarAsync(new UsuarioSistema
        {
            NombreCompleto = "Clave corta",
            NombreUsuario = "clave.corta",
            Clave = "123"
        })).Exito);

        Assert.False((await service.RegistrarAsync(new UsuarioSistema
        {
            NombreCompleto = "Duplicado",
            NombreUsuario = "ADMIN",
            Clave = "clave123"
        })).Exito);
    }
}
