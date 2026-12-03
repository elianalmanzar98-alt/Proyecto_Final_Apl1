<<<<<<< HEAD
using System.Globalization;
using GoldCrew.Data;
using GoldCrew.Services;
using GoldCrew.Services.Seed;
using GoldCrew.Web.Security;
using Microsoft.AspNetCore.Components.Authorization;
=======
using RegistroInventario.Services;
>>>>>>> origin/fix/bd-y-nuevas-funciones
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Components;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var cultura = new CultureInfo("es-DO");
cultura.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

<<<<<<< HEAD
builder.Services.AddDbContextFactory<GoldCrewDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());

// Servicios de negocio
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
=======
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=RegistroInventario.db";

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));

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
>>>>>>> origin/fix/bd-y-nuevas-funciones

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<GoldCrewDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();