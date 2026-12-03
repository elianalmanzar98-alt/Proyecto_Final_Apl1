namespace RegistroInventario.Services;

public class InventarioActualizadoNotifier
{
    public event Func<Task>? OnCambioInventario;
    public event Func<StockActualizado, Task>? OnStockActualizado;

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
}