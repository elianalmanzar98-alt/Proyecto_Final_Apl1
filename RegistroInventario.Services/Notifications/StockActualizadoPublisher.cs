using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Services.Notifications;

internal static class StockActualizadoPublisher
{
    public static async Task PublicarAsync(
        AppDbContext context,
        IStockActualizadoNotifier notifier,
        IEnumerable<int> productoIds,
        CancellationToken cancellationToken = default)
    {
        var ids = productoIds.Distinct().ToArray();
        if (ids.Length == 0)
            return;

        var productos = await context.Productos
            .AsNoTracking()
            .Where(producto => ids.Contains(producto.ProductoId))
            .ToListAsync(cancellationToken);

        foreach (var producto in productos)
        {
            await notifier.NotificarAsync(
                new StockActualizado(
                    producto.ProductoId,
                    producto.Nombre,
                    producto.StockActual,
                    DateTimeOffset.UtcNow),
                cancellationToken);
        }
    }
}
