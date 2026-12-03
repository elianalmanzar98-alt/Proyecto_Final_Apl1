namespace RegistroInventario.Services;

public class InventarioActualizadoNotifier
{
    public event Func<Task>? OnCambioInventario;

    public async Task NotificarCambioAsync()
    {
        if (OnCambioInventario is not null)
        {
            await OnCambioInventario.Invoke();
        }
    }
}