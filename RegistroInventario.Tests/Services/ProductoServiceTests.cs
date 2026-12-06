using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class ProductoServiceTests
{
    [Fact]
    public async Task GuardarConsultarActualizarYEliminarAsync_AdministraProductoYNotificaCambioDeStock()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var notifier = new RecordingStockActualizadoNotifier();
        var service = new ProductoService(database.Factory, notifier);
        var producto = CrearProducto();

        var creacion = await service.GuardarAsync(producto);
        var recuperado = await service.BuscarPorIdAsync(producto.ProductoId);
        var filtrados = await service.ConsultarAsync(
            filtro: "SKU-PRUEBA",
            categoriaId: 1,
            fechaDesde: new DateTime(2026, 11, 1),
            fechaHasta: new DateTime(2026, 11, 30),
            soloActivos: true,
            soloBajoStock: true);

        Assert.True(creacion.Exito);
        Assert.Equal("SKU-PRUEBA", recuperado?.Codigo);
        Assert.Single(filtrados);
        Assert.Single(notifier.Actualizaciones);

        recuperado!.Nombre = "Producto actualizado";
        recuperado.StockActual = 6;
        var imagenPersonalizada = $" https://example.com/{new string('a', 350)}.jpg ";
        recuperado.ImagenUrl = imagenPersonalizada;
        Assert.True((await service.GuardarAsync(recuperado)).Exito);
        var productoActualizado = await service.BuscarPorIdAsync(producto.ProductoId);
        Assert.Equal("Producto actualizado", productoActualizado?.Nombre);
        Assert.Equal(imagenPersonalizada.Trim(), productoActualizado?.ImagenUrl);
        Assert.Equal(2, notifier.Actualizaciones.Count);

        Assert.True((await service.EliminarAsync(producto.ProductoId)).Exito);
        Assert.Null(await service.BuscarPorIdAsync(producto.ProductoId));
    }

    [Fact]
    public async Task GuardarAsync_RechazaPrecioNoValidoYCodigoDuplicado()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var service = new ProductoService(database.Factory, new RecordingStockActualizadoNotifier());

        var precioInvalido = CrearProducto();
        precioInvalido.PrecioCompra = 0;
        Assert.False((await service.GuardarAsync(precioInvalido)).Exito);

        var duplicado = CrearProducto();
        duplicado.Codigo = "5678-RB";
        Assert.False((await service.GuardarAsync(duplicado)).Exito);
    }

    private static Producto CrearProducto() => new()
    {
        Codigo = " SKU-PRUEBA ",
        Nombre = "Producto de prueba",
        UnidadMedida = "Unidad",
        PrecioCompra = 10,
        PrecioVenta = 15,
        StockActual = 5,
        StockMinimo = 5,
        FechaIngreso = new DateTime(2026, 11, 12),
        CategoriaId = 1,
        ProveedorId = 1,
        UbicacionAlmacenId = 1
    };
}
