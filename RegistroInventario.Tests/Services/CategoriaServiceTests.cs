using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Models;
using RegistroInventario.Services;
using Xunit;

namespace RegistroInventario.Tests.Services;

public sealed class CategoriaServiceTests
{
    [Fact]
    public async Task ResumenProductosAsync_IncluyeCategoriasSinProductos()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var factory = new TestDbContextFactory(options);

        await using (var context = new AppDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();
            context.Categorias.Add(new Categoria { Nombre = "Bebidas" });
            await context.SaveChangesAsync();
        }

        var resumen = await new CategoriaService(factory).ResumenProductosAsync();

        var categoria = Assert.Single(resumen, item => item.Categoria == "Bebidas");
        Assert.Equal(0, categoria.Cantidad);
    }

    [Fact]
    public async Task ResumenProductosAsync_CalculaExistenciasYValorYFiltraPorFechaDeCategoria()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var factory = new TestDbContextFactory(options);

        await using (var context = new AppDbContext(options))
            await context.Database.EnsureCreatedAsync();

        var resumen = await new CategoriaService(factory).ResumenProductosAsync(
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 1));

        var categoria = Assert.Single(resumen);
        Assert.Equal("Rones y Destilados", categoria.Categoria);
        Assert.Equal(2, categoria.Cantidad);
        Assert.Equal(65, categoria.UnidadesEnStock);
        Assert.Equal(70_600m, categoria.ValorInventario);
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(CreateDbContext());
    }
}
