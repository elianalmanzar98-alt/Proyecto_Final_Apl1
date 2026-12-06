using RegistroInventario.Models;

namespace RegistroInventario.Services;

public class SesionService
{
    public UsuarioSistema? UsuarioActual { get; private set; }

    public bool EstaAutenticado => UsuarioActual is not null;

    public event Action? OnChange;

    public void EstablecerSesion(UsuarioSistema usuario)
    {
        UsuarioActual = usuario;
        NotificarCambio();
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
        NotificarCambio();
    }

    private void NotificarCambio() => OnChange?.Invoke();
}
