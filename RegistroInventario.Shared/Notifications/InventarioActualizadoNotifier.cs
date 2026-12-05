namespace RegistroInventario.Shared.Notifications;

public class InventarioActualizadoNotifier
{
    public event Func<Task>? OnCambioInventario;
    public event Func<StockActualizado, Task>? OnStockActualizado;
    public event Func<bool, Task>? OnEstadoSignalRChanged;

    public bool SignalRConectado { get; private set; }

    public async Task NotificarCambioAsync()
    {
        if (OnCambioInventario is not null)
        {
            await OnCambioInventario.Invoke();
        }
    }

    public async Task NotificarStockActualizadoAsync(StockActualizado actualizacion)
    {
        var handlers = OnStockActualizado;
        if (handlers is null)
            return;

        foreach (var handler in handlers.GetInvocationList().Cast<Func<StockActualizado, Task>>())
            await handler(actualizacion);
    }

    public async Task NotificarEstadoSignalRAsync(bool conectado)
    {
        if (SignalRConectado == conectado)
            return;

        SignalRConectado = conectado;
        var handlers = OnEstadoSignalRChanged;
        if (handlers is null)
            return;

        foreach (var handler in handlers.GetInvocationList().Cast<Func<bool, Task>>())
            await handler(conectado);
    }
}