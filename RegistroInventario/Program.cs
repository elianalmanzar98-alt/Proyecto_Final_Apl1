using RegistroInventario.Services;
using Microsoft.EntityFrameworkCore;
using RegistroInventario.Context;
using RegistroInventario.Components;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Cultura con fecha corta estricta dd/MM/yyyy
var cultura = new CultureInfo("es-DO");
cultura.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Factory: recomendado en Blazor Server para evitar errores de concurrencia del DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=RegistroInventario.db";

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Servicios de negocio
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

var app = builder.Build();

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