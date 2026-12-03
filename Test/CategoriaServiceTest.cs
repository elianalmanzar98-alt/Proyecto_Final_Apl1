
using GoldCrew.Data.Enums;
using GoldCrew.Data.Models;
using GoldCrew.Services;
namespace GoldCrew.Tests;

public class CategoriaServiceTests : IDisposable
{
    private readonly TestDbFactory _f = new();
    private CategoriaService Sut() => new(_f);
    public void Dispose() => _f.Dispose();

    private async Task CrearProductoActivoAsync(int categoriaId)
    {
        await using var db = _f.CreateDbContext();
        var prov = new Proveedor { Nombre = "Prov Test", Rnc = "123456789" };
        db.Productos.Add(new Producto { Codigo = "T-001", Nombre = "Producto Test", CategoriaId = categoriaId,
            Proveedor = prov, UnidadMedida = UnidadMedida.Unidad });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Crear_Valida_GuardaComoActiva()
    {
        var c = await Sut().CrearAsync(new Categoria { Nombre = "  Bebidas  " });
        Assert.True(c.Id > 0);
        Assert.Equal("Bebidas", c.Nombre);
        Assert.True(c.Activo);
    }

    [Fact]
    public async Task Crear_NombreVacio_IndicaCampoNombre()
    {
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => Sut().CrearAsync(new Categoria { Nombre = " " }));
        Assert.Contains("'Nombre'", ex.Message);
        Assert.Contains("Categorias", ex.Message);
    }

    [Fact]
    public async Task Crear_NombreDuplicado_Lanza()
    {
        await Sut().CrearAsync(new Categoria { Nombre = "Licores" });
        await Assert.ThrowsAsync<ReglaNegocioException>(() => Sut().CrearAsync(new Categoria { Nombre = "Licores" }));
    }

    [Fact]
    public async Task Actualizar_CambiaNombreYDescripcion()
    {
        var c = await Sut().CrearAsync(new Categoria { Nombre = "Limpieza" });
        var r = await Sut().ActualizarAsync(new Categoria { Id = c.Id, Nombre = "Limpieza e Higiene", Descripcion = "Desinfectantes" });
        Assert.Equal("Limpieza e Higiene", r.Nombre);
        Assert.Equal("Desinfectantes", (await Sut().ObtenerAsync(c.Id))!.Descripcion);
    }

    [Fact]
    public async Task Actualizar_Inexistente_Lanza()
    {
        await Assert.ThrowsAsync<ReglaNegocioException>(() => Sut().ActualizarAsync(new Categoria { Id = 999, Nombre = "X" }));
    }

    [Fact]

    public async Task Eliminar_ConProductosActivos_Lanza()
    {
        var c = await Sut().CrearAsync(new Categoria { Nombre = "Cocina" });
        await CrearProductoActivoAsync(c.Id);
        
        await Assert.ThrowsAsync<ReglaNegocioException>(() => Sut().EliminarAsync(c.Id));
    }

    [Fact]
    public async Task Eliminar_SinProductos_EsLogica()
    {
        var c = await Sut().CrearAsync(new Categoria { Nombre = "Empaques" });
        await Sut().EliminarAsync(c.Id);
        Assert.False((await Sut().ObtenerAsync(c.Id))!.Activo);
        Assert.Empty(await Sut().ListarAsync());
        Assert.Single(await Sut().ListarAsync(incluirInactivas: true));
    }

    [Fact]
    public async Task Listar_FiltraPorTexto()
    {
        await Sut().CrearAsync(new Categoria { Nombre = "Bebidas" });
        await Sut().CrearAsync(new Categoria { Nombre = "Licores" });
        var r = await Sut().ListarAsync("Beb");
        Assert.Single(r);
        Assert.Equal("Bebidas", r[0].Nombre);
    }

    [Fact]
    public async Task Resumen_CuentaSoloProductosActivos()
    {
        var c = await Sut().CrearAsync(new Categoria { Nombre = "Bebidas" });
        await CrearProductoActivoAsync(c.Id);
        var r = await Sut().ResumenProductosAsync();
        Assert.Equal(1, r.Single(x => x.Categoria == "Bebidas").Cantidad);
    }
}