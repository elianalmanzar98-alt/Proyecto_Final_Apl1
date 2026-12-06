namespace RegistroInventario.Shared.Notifications;

public interface IStockActualizadoNotifier
{
    Task NotificarAsync(StockActualizado actualizacion, CancellationToken cancellationToken = default);
}
