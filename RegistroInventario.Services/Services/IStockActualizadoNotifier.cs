namespace RegistroInventario.Services;

public sealed record StockActualizado(
    int ProductoId,
    string NombreProducto,
    int StockActual,
    DateTimeOffset FechaActualizacion);

public interface IStockActualizadoNotifier
{
    Task NotificarAsync(StockActualizado actualizacion, CancellationToken cancellationToken = default);
}
