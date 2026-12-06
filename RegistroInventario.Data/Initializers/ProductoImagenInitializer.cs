using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RegistroInventario.Context;

namespace RegistroInventario.Data.Initializers;

public static class ProductoImagenInitializer
{
    private static readonly IReadOnlyDictionary<string, string> ImagenesPorCodigo =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["2040-AGUA"] = "https://images.unsplash.com/photo-1560023907-5f339617ea30?auto=format&fit=crop&w=300&q=80",
            ["1001-CERV"] = "https://images.unsplash.com/photo-1608270586620-248524c67de9?auto=format&fit=crop&w=300&q=80",
            ["3090-NACH"] = "https://images.unsplash.com/photo-1513456852971-30c0b8199d4d?auto=format&fit=crop&w=300&q=80",
            ["5678-RB"] = "https://images.unsplash.com/photo-1514362545857-3bc16c4c7d1b?auto=format&fit=crop&w=300&q=80",
            ["8807-TDJ"] = "https://images.unsplash.com/photo-1516535794938-6063878f08cc?auto=format&fit=crop&w=300&q=80"
        };

    public static async Task<int> ActualizarImagenesAsync(
        AppDbContext db,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var codigos = ImagenesPorCodigo.Keys.ToArray();
        var productos = await db.Productos
            .AsNoTracking()
            .Where(producto => codigos.Contains(producto.Codigo))
            .Select(producto => new { producto.Codigo, producto.ImagenUrl })
            .ToListAsync(cancellationToken);

        var productosPorCodigo = productos.ToDictionary(
            producto => producto.Codigo,
            StringComparer.Ordinal);

        var faltantes = codigos
            .Where(codigo => !productosPorCodigo.ContainsKey(codigo))
            .ToArray();

        if (faltantes.Length > 0)
            logger.LogWarning("No se actualizaron productos inexistentes: {Codigos}", string.Join(", ", faltantes));

        var pendientes = ImagenesPorCodigo
            .Where(imagen => productosPorCodigo.TryGetValue(imagen.Key, out var producto) &&
                            string.IsNullOrWhiteSpace(producto.ImagenUrl))
            .Select(imagen => new
            {
                imagen.Key,
                imagen.Value,
                ImagenActual = productosPorCodigo[imagen.Key].ImagenUrl
            })
            .ToArray();

        if (pendientes.Length == 0)
            return 0;

        var estrategia = db.Database.CreateExecutionStrategy();
        var actualizados = await estrategia.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var cantidadActualizada = 0;

            foreach (var imagen in pendientes)
            {
                cantidadActualizada += await db.Productos
                    .Where(producto => producto.Codigo == imagen.Key && producto.ImagenUrl == imagen.ImagenActual)
                    .ExecuteUpdateAsync(
                        setters => setters.SetProperty(producto => producto.ImagenUrl, imagen.Value),
                        cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return cantidadActualizada;
        });
        logger.LogInformation("Se actualizaron las imagenes de {Cantidad} productos existentes.", actualizados);
        return actualizados;
    }
}
