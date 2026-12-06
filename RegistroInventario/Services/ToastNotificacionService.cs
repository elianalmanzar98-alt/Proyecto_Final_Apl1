namespace RegistroInventario.Services;

public enum TipoToast
{
    Exito,
    Error
}

public sealed record ToastMensaje(string Texto, TipoToast Tipo);

public sealed class ToastNotificacionService
{
    public event Action<ToastMensaje>? NotificacionSolicitada;

    public void MostrarExito(string texto) => Publicar(texto, TipoToast.Exito);

    public void MostrarError(string texto) => Publicar(texto, TipoToast.Error);

    private void Publicar(string texto, TipoToast tipo)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("El mensaje de notificación no puede estar vacío.", nameof(texto));

        NotificacionSolicitada?.Invoke(new ToastMensaje(texto, tipo));
    }
}
