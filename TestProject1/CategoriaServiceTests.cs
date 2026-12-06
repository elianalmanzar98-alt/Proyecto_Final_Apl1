using GoldCrew.Services;
using Xunit;
using static GoldCrew.Data.Models.Usuario;

namespace TestProject1;

public class CategoriaServiceTests
{
    [Fact]
    public async Task CrearAsync_CategoriaValida_CreaYActivaCategoria()
    {
        // Arrange
        var factory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var servicio = new CategoriaService(factory);
        var nueva = new Categoria
        {
            Nombre = "  Electrónica  ",
            Descripcion = "Dispositivos y accesorios",
            Activo = false
        };

        // Act
        var creada = await servicio.CrearAsync(nueva);

        // Assert
        Assert.True(creada.Id > 0);
        Assert.Equal("Electrónica", creada.Nombre);
        Assert.True(creada.Activo);
    }

    [Fact]
    public async Task CrearAsync_NombreDuplicado_LanzaReglaNegocioException()
    {
        // Arrange
        var factory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var servicio = new CategoriaService(factory);
        await servicio.CrearAsync(new Categoria { Nombre = "Bebidas" });

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.CrearAsync(new Categoria { Nombre = "Bebidas" }));

        Assert.Contains("ya existe", ex.Message);
    }

    [Fact]
    public async Task EliminarAsync_ConProductoActivoAsociado_LanzaReglaNegocioException()
    {
        // Arrange
        var factory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var servicio = new CategoriaService(factory);
        var categoria = await servicio.CrearAsync(new Categoria { Nombre = "Almacén" });

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.Productos.Add(new Producto
            {
                Codigo = "P-001",
                Nombre = "Arroz",
                CategoriaId = categoria.Id,
                Activo = true
            });
            await db.SaveChangesAsync();
        }

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.EliminarAsync(categoria.Id));

        Assert.Contains("productos activos asociados", ex.Message);
    }
}