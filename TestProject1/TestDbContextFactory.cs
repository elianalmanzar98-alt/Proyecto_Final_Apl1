using GoldCrew.Data;
using Microsoft.EntityFrameworkCore;

namespace TestProject1;

public sealed class TestDbContextFactory : IDbContextFactory<GoldCrewDbContext>
{
    private readonly DbContextOptions<GoldCrewDbContext> _options;

    public TestDbContextFactory(string databaseName)
    {
        _options = new DbContextOptionsBuilder<GoldCrewDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
    }

    public GoldCrewDbContext CreateDbContext() => new(_options);

    public ValueTask<GoldCrewDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        => ValueTask.FromResult(CreateDbContext());
}