using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Shared.Notifications;

namespace RegistroInventario.Tests.Services;

internal sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    private SqliteTestDatabase(SqliteConnection connection, DbContextOptions<AppDbContext> options)
    {
        _connection = connection;
        _options = options;
        Factory = new TestDbContextFactory(options);
    }

    public IDbContextFactory<AppDbContext> Factory { get; }

    public static async Task<SqliteTestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var database = new SqliteTestDatabase(connection, options);

        await using var context = database.CreateContext();
        await context.Database.EnsureCreatedAsync();
        return database;
    }

    public AppDbContext CreateContext() => new(_options);

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(CreateDbContext());
    }
}

internal sealed class RecordingStockActualizadoNotifier : IStockActualizadoNotifier
{
    public List<StockActualizado> Actualizaciones { get; } = [];

    public Task NotificarAsync(
        StockActualizado actualizacion,
        CancellationToken cancellationToken = default)
    {
        Actualizaciones.Add(actualizacion);
        return Task.CompletedTask;
    }
}
