
using GoldCrew.Data.Enums;
using GoldCrew.Data.Models;
using GoldCrew.Services;
namespace GoldCrew.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly TestDbFactory _f = new();
    public void Dispose() => _f.Dispose();

    private async Task<AuthService> ConUsuarioAsync(bool activo = true)
    {
        await using var db = _f.CreateDbContext();
        db.Usuarios.Add(new Usuario { NombreUsuario = "admin", NombreCompleto = "Admin", Rol = RolUsuario.Administrador,
        ClaveHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"), Activo = activo });
        await db.SaveChangesAsync();

        return new AuthService(_f);
    }

    [Fact]
    public async Task Login_Correcto_DevuelveSesionConRol()
    {
        var s = await (await ConUsuarioAsync()).LoginAsync("admin", "Admin123*");
        Assert.NotNull(s);
        Assert.Equal("Administrador", s!.Rol);
    }

    [Fact]
    public async Task Login_ClaveIncorrecta_DevuelveNull() =>
        Assert.Null(await (await ConUsuarioAsync()).LoginAsync("admin", "mala"));

    [Fact]
    public async Task Login_UsuarioInactivo_DevuelveNull() =>
        Assert.Null(await (await ConUsuarioAsync(activo: false)).LoginAsync("admin", "Admin123*"));


    [Fact]

    public async Task Login_CamposVacios_DevuelveNull() =>
        Assert.Null(await new AuthService(_f).LoginAsync("", ""));
}