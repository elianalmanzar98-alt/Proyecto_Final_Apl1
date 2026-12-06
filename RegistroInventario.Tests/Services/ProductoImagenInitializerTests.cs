using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RegistroInventario.Context;
using RegistroInventario.Data.Initializers;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class ProductoImagenInitializerTests
{
    [Fact]
    public async Task ActualizarImagenesAsync_SoloCompletaImagenesVaciasYSobreviveUrlsPersonalizadas()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        await context.Productos
            .Where(producto => producto.Codigo == "2040-AGUA")
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                producto => producto.ImagenUrl,
                "https://example.com/imagen-personalizada-del-usuario.jpg"));
        await context.Productos
            .Where(producto => producto.Codigo == "1001-CERV")
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                producto => producto.ImagenUrl,
                (string?)null));
        await context.Productos
            .Where(producto => producto.Codigo == "3090-NACH")
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                producto => producto.ImagenUrl,
                "   "));

        var antes = await context.Productos
            .AsNoTracking()
            .Where(producto => producto.Codigo == "2040-AGUA")
            .Select(producto => new
            {
                producto.ProductoId,
                producto.Codigo,
                producto.Nombre,
                producto.UnidadMedida,
                producto.PrecioCompra,
                producto.PrecioVenta,
                producto.StockActual,
                producto.StockMinimo,
                producto.CategoriaId,
                producto.ProveedorId,
                producto.Activo,
                producto.FechaIngreso
            })
            .SingleAsync();

        var cantidadActualizada = await ProductoImagenInitializer.ActualizarImagenesAsync(
            context,
            NullLogger.Instance);

        context.ChangeTracker.Clear();
        var despues = await context.Productos
            .AsNoTracking()
            .SingleAsync(producto => producto.Codigo == "2040-AGUA");

        Assert.Equal(2, cantidadActualizada);
        Assert.Equal("https://example.com/imagen-personalizada-del-usuario.jpg", despues.ImagenUrl);
        Assert.Equal(antes.ProductoId, despues.ProductoId);
        Assert.Equal(antes.Codigo, despues.Codigo);
        Assert.Equal(antes.Nombre, despues.Nombre);
        Assert.Equal(antes.UnidadMedida, despues.UnidadMedida);
        Assert.Equal(antes.PrecioCompra, despues.PrecioCompra);
        Assert.Equal(antes.PrecioVenta, despues.PrecioVenta);
        Assert.Equal(antes.StockActual, despues.StockActual);
        Assert.Equal(antes.StockMinimo, despues.StockMinimo);
        Assert.Equal(antes.CategoriaId, despues.CategoriaId);
        Assert.Equal(antes.ProveedorId, despues.ProveedorId);
        Assert.Equal(antes.Activo, despues.Activo);
        Assert.Equal(antes.FechaIngreso, despues.FechaIngreso);

        Assert.Equal(
            "https://images.unsplash.com/photo-1608270586620-248524c67de9?auto=format&fit=crop&w=300&q=80",
            (await context.Productos.SingleAsync(producto => producto.Codigo == "1001-CERV")).ImagenUrl);
        Assert.Equal(
            "https://images.unsplash.com/photo-1513456852971-30c0b8199d4d?auto=format&fit=crop&w=300&q=80",
            (await context.Productos.SingleAsync(producto => producto.Codigo == "3090-NACH")).ImagenUrl);

        Assert.Equal(
            0,
            await ProductoImagenInitializer.ActualizarImagenesAsync(context, NullLogger.Instance));
    }
}
