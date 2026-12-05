using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class SesionServiceTests
{
    [Fact]
    public void EstablecerSesionYcerrarSesion_ActualizaEstadoYNotifica()
    {
        var service = new SesionService();
        var notificaciones = 0;
        service.OnChange += () => notificaciones++;
        var usuario = new UsuarioSistema { UsuarioSistemaId = 7, NombreCompleto = "Usuario" };

        service.EstablecerSesion(usuario);

        Assert.True(service.EstaAutenticado);
        Assert.Same(usuario, service.UsuarioActual);
        Assert.Equal(1, notificaciones);

        service.CerrarSesion();

        Assert.False(service.EstaAutenticado);
        Assert.Null(service.UsuarioActual);
        Assert.Equal(2, notificaciones);
    }
}
