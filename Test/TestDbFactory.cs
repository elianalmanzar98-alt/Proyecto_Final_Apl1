using System.Data.Common;

namespace RegistroInventario.Test;

public sealed class TestDbFactory : IDbContextFactory<GoldCrewDbContext>, IDisposable
{
    private readonly SqliteConnetion _conn =new ("DbDataSource=:memory");
    private readonly DbConbtextOptions<GoldCrewDbContext>_opts;

    public TestDbFactory()
    {
        _conn.open();
        _opts = new DbConbtextOptions<GoldCrewDbContext>.UseSqlite(_conn).Options;
        using var db= new GoldCrewDbContext(_opts);
        db.Database.EnsureCreated();
    }
    public GoldCrewDbontext CreateDbContext()=>new(_opts);
    public void Dispose()=> _conn.Dispose();
}