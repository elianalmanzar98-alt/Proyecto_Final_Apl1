namespace RegistroInventario.Shared.Notifications;

public sealed record StockActualizado(
    int ProductoId,
    string NombreProducto,
    int StockActual,
    DateTimeOffset FechaActualizacion);
