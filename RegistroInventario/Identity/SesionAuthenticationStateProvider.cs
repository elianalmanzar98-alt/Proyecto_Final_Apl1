using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using RegistroInventario.Services;

namespace RegistroInventario.Identity;

public sealed class SesionAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly SesionService _sesionService;

    public SesionAuthenticationStateProvider(SesionService sesionService)
    {
        _sesionService = sesionService;
        _sesionService.OnChange += NotificarCambio;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(CrearEstadoAutenticacion());
    }

    private AuthenticationState CrearEstadoAutenticacion()
    {
        var usuario = _sesionService.UsuarioActual;
        if (usuario is null || !usuario.Activo || usuario.Eliminado)
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        var rolAutorizacion = string.Equals(usuario.Rol, "Admin", StringComparison.OrdinalIgnoreCase)
            ? "Administrador"
            : usuario.Rol;
        var identidad = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioSistemaId.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario),
            new Claim(ClaimTypes.Role, rolAutorizacion)
        ],
        authenticationType: "Sesion",
        nameType: ClaimTypes.Name,
        roleType: ClaimTypes.Role);

        return new AuthenticationState(new ClaimsPrincipal(identidad));
    }

    private void NotificarCambio() =>
        NotifyAuthenticationStateChanged(Task.FromResult(CrearEstadoAutenticacion()));

    public void Dispose() => _sesionService.OnChange -= NotificarCambio;
}
