using Microsoft.AspNetCore.SignalR;
using RegistroInventario.Hubs;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Notifications;

public sealed class SignalRStockActualizadoNotifier(IHubContext<InventarioHub> hubContext)
    : IStockActualizadoNotifier
{
    public Task NotificarAsync(StockActualizado actualizacion, CancellationToken cancellationToken = default) =>
        hubContext.Clients.All.SendAsync("StockActualizado", actualizacion, cancellationToken);
}
