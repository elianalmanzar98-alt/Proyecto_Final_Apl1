using System.Globalization;
using ApexCharts;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Components;
using RegistroInventario.Context;
using RegistroInventario.Data.Initializers;
using RegistroInventario.Hubs;
using RegistroInventario.Notifications;
using RegistroInventario.Services;
using RegistroInventario.Shared.Notifications;


var builder = WebApplication.CreateBuilder(args);

var cultura = new CultureInfo("es-DO");
cultura.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddApexCharts();
builder.Services.AddSignalR();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

builder.Services.AddDbContextFactory<AppDbContext>(options =>options.UseSqlServer(
        connectionString,
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null)));

builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<ProveedorService>();
builder.Services.AddScoped<UbicacionAlmacenService>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<InformeBajaService>();
builder.Services.AddScoped<ReporteIncidenteService>();
builder.Services.AddScoped<OrdenCompraService>();
builder.Services.AddScoped<NotaDespachoService>();
builder.Services.AddScoped<MovimientoInventarioService>();
builder.Services.AddScoped<UsuarioSistemaService>();
builder.Services.AddScoped<SesionService>();
builder.Services.AddScoped<TareaCaducidadService>();
builder.Services.AddScoped<InventarioActualizadoNotifier>();
builder.Services.AddScoped<IStockActualizadoNotifier, SignalRStockActualizadoNotifier>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    await ProductoImagenInitializer.ActualizarImagenesAsync(db, app.Logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapHub<InventarioHub>("/inventarioHub");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();