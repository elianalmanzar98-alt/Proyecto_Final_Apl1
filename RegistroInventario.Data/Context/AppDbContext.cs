using RegistroInventario.Models;
using Microsoft.EntityFrameworkCore;

namespace RegistroInventario.Context;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<UbicacionAlmacen> UbicacionesAlmacen => Set<UbicacionAlmacen>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<InformeBaja> InformesBaja => Set<InformeBaja>();
    public DbSet<ReporteIncidente> ReportesIncidentes => Set<ReporteIncidente>();
    public DbSet<TareaCaducidad> TareasCaducidades => Set<TareaCaducidad>();

    public DbSet<OrdenCompra> OrdenesCompra => Set<OrdenCompra>();
    public DbSet<OrdenCompraDetalle> OrdenCompraDetalles => Set<OrdenCompraDetalle>();
    public DbSet<NotaDespacho> NotasDespacho => Set<NotaDespacho>();
    public DbSet<NotaDespachoDetalle> NotaDespachoDetalles => Set<NotaDespachoDetalle>();

    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<UsuarioSistema> UsuariosSistema => Set<UsuarioSistema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(decimal) ||
                    Nullable.GetUnderlyingType(property.ClrType) == typeof(decimal))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(property.Name)
                        .HasColumnType("decimal(18,2)");
                }
            }
        }

        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.Codigo)
            .IsUnique();

        modelBuilder.Entity<UbicacionAlmacen>()
            .HasIndex(u => u.Codigo)
            .IsUnique();

        modelBuilder.Entity<UsuarioSistema>()
            .HasIndex(u => u.NombreUsuario)
            .IsUnique();

        modelBuilder.Entity<OrdenCompra>()
            .HasMany(o => o.Detalles)
            .WithOne(d => d.OrdenCompra)
            .HasForeignKey(d => d.OrdenCompraId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NotaDespacho>()
            .HasMany(n => n.Detalles)
            .WithOne(d => d.NotaDespacho)
            .HasForeignKey(d => d.NotaDespachoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.UbicacionAlmacen)
            .WithMany(u => u.Productos)
            .HasForeignKey(p => p.UbicacionAlmacenId)
            .OnDelete(DeleteBehavior.SetNull);

        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            if (fk.DeleteBehavior == DeleteBehavior.Cascade &&
                fk.PrincipalEntityType.ClrType != typeof(OrdenCompra) &&
                fk.PrincipalEntityType.ClrType != typeof(NotaDespacho))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { CategoriaId = 1, Nombre = "Rones y Destilados", Descripcion = "Bebidas destiladas y licores añejos", FechaRegistro = new DateTime(2026, 10, 01), Activa = true },
            new Categoria { CategoriaId = 2, Nombre = "Cervezas y Maltas", Descripcion = "Cervezas nacionales, artesanales y maltas", FechaRegistro = new DateTime(2026, 10, 02), Activa = true },
            new Categoria { CategoriaId = 3, Nombre = "Aguas y Refrescos", Descripcion = "Aguas embotelladas, jugos y refrescos", FechaRegistro = new DateTime(2026, 10, 03), Activa = true },
            new Categoria { CategoriaId = 4, Nombre = "Insumos de Bar", Descripcion = "Hielo, sorbetes, servilletas y cristalería", FechaRegistro = new DateTime(2026, 10, 04), Activa = true },
            new Categoria { CategoriaId = 5, Nombre = "Snacks y Aperitivos", Descripcion = "Pica-pollo, maní, papas y picaderas", FechaRegistro = new DateTime(2026, 10, 05), Activa = true }
        );

        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { ProveedorId = 1, Nombre = "Distribuidora Norte SRL", Rnc = "131-45892-1", Telefono = "809-587-1120", Correo = "ventas@distnorte.do", Direccion = "Av. Libertad #45, Tenares", FechaRegistro = new DateTime(2026, 10, 01), Activo = true },
            new Proveedor { ProveedorId = 2, Nombre = "Cervecería del Cibao", Rnc = "101-88940-3", Telefono = "809-244-8890", Correo = "pedidos@cervcibao.do", Direccion = "Carr. Duarte Km 5, SFM", FechaRegistro = new DateTime(2026, 10, 02), Activo = true },
            new Proveedor { ProveedorId = 3, Nombre = "Aguas y Bebidas del Valle", Rnc = "130-99210-7", Telefono = "809-587-4431", Correo = "logistica@aguasvalle.do", Direccion = "C/ Duarte #19, Tenares", FechaRegistro = new DateTime(2026, 10, 03), Activo = true },
            new Proveedor { ProveedorId = 4, Nombre = "Suministros Gastronómicos RD", Rnc = "132-11450-9", Telefono = "809-725-3310", Correo = "contacto@sumigastro.do", Direccion = "Av. Colón #88, La Vega", FechaRegistro = new DateTime(2026, 10, 04), Activo = true },
            new Proveedor { ProveedorId = 5, Nombre = "Picaderas y Más Caribe", Rnc = "131-77631-2", Telefono = "809-587-9012", Correo = "ordenes@picaderascaribe.do", Direccion = "C/ 27 de Febrero #12, Tenares", FechaRegistro = new DateTime(2026, 10, 05), Activo = true }
        );

        modelBuilder.Entity<UbicacionAlmacen>().HasData(
            new UbicacionAlmacen { UbicacionAlmacenId = 1, Codigo = "AL-01", Zona = "Anaquel Principal Licores", CapacidadMaxima = 200, FechaCreacion = new DateTime(2026, 10, 01), Ocupada = true },
            new UbicacionAlmacen { UbicacionAlmacenId = 2, Codigo = "BI-02", Zona = "Cámara Fría / Bebidas", CapacidadMaxima = 500, FechaCreacion = new DateTime(2026, 10, 01), Ocupada = true },
            new UbicacionAlmacen { UbicacionAlmacenId = 3, Codigo = "AL-03", Zona = "Estante Seco Aperitivos", CapacidadMaxima = 300, FechaCreacion = new DateTime(2026, 10, 02), Ocupada = true },
            new UbicacionAlmacen { UbicacionAlmacenId = 4, Codigo = "BI-04", Zona = "Zona de Insumos y Bar", CapacidadMaxima = 250, FechaCreacion = new DateTime(2026, 10, 03), Ocupada = true },
            new UbicacionAlmacen { UbicacionAlmacenId = 5, Codigo = "A2-01", Zona = "Tarima de Reposición", CapacidadMaxima = 400, FechaCreacion = new DateTime(2026, 10, 04), Ocupada = false }
        );

        modelBuilder.Entity<Producto>().HasData(
            new Producto { ProductoId = 1, Codigo = "5678-RB", Nombre = "Ron Barceló Añejo 750ml", UnidadMedida = "Botella", PrecioCompra = 480.00m, PrecioVenta = 750.00m, StockActual = 45, StockMinimo = 15, FechaVencimiento = new DateTime(2028, 12, 31), FechaIngreso = new DateTime(2026, 10, 05), ImagenUrl = "/images/ron-barcelo.jpg", Activo = true, CategoriaId = 1, ProveedorId = 1, UbicacionAlmacenId = 1 },
            new Producto { ProductoId = 2, Codigo = "8807-TDJ", Nombre = "Tequila Don Julio 70 750ml", UnidadMedida = "Botella", PrecioCompra = 2450.00m, PrecioVenta = 3600.00m, StockActual = 20, StockMinimo = 8, FechaVencimiento = new DateTime(2029, 06, 15), FechaIngreso = new DateTime(2026, 10, 06), ImagenUrl = "/images/tequila-dj70.jpg", Activo = true, CategoriaId = 1, ProveedorId = 1, UbicacionAlmacenId = 1 },
            new Producto { ProductoId = 3, Codigo = "1001-CERV", Nombre = "Cerveza Fría Artesanal Pack 6", UnidadMedida = "Pack", PrecioCompra = 390.00m, PrecioVenta = 600.00m, StockActual = 60, StockMinimo = 20, FechaVencimiento = new DateTime(2027, 05, 10), FechaIngreso = new DateTime(2026, 10, 07), ImagenUrl = "/images/cerveza-pack.jpg", Activo = true, CategoriaId = 2, ProveedorId = 2, UbicacionAlmacenId = 2 },
            new Producto { ProductoId = 4, Codigo = "2040-AGUA", Nombre = "Agua Purificada Valle 24x500ml", UnidadMedida = "Caja", PrecioCompra = 220.00m, PrecioVenta = 380.00m, StockActual = 80, StockMinimo = 25, FechaVencimiento = new DateTime(2027, 09, 20), FechaIngreso = new DateTime(2026, 10, 08), ImagenUrl = "/images/agua-valle.jpg", Activo = true, CategoriaId = 3, ProveedorId = 3, UbicacionAlmacenId = 2 },
            new Producto { ProductoId = 5, Codigo = "3090-NACH", Nombre = "Nachos y Dip Familiar", UnidadMedida = "Caja", PrecioCompra = 550.00m, PrecioVenta = 900.00m, StockActual = 30, StockMinimo = 10, FechaVencimiento = new DateTime(2027, 03, 01), FechaIngreso = new DateTime(2026, 10, 10), ImagenUrl = "/images/nachos-dip.jpg", Activo = true, CategoriaId = 5, ProveedorId = 5, UbicacionAlmacenId = 3 }
        );

        modelBuilder.Entity<InformeBaja>().HasData(
            new InformeBaja { InformeBajaId = 1, NumeroInforme = "BAJ-2026-001", FechaBaja = new DateTime(2026, 10, 12), Motivo = "Dañado", CantidadAfectada = 2, Observaciones = "Botella fisurada durante descarga", Responsable = "Joselito Pérez", ProductoId = 1 },
            new InformeBaja { InformeBajaId = 2, NumeroInforme = "BAJ-2026-002", FechaBaja = new DateTime(2026, 10, 15), Motivo = "Merma", CantidadAfectada = 3, Observaciones = "Empaque húmedo en cámara", Responsable = "Joselito Pérez", ProductoId = 3 },
            new InformeBaja { InformeBajaId = 3, NumeroInforme = "BAJ-2026-003", FechaBaja = new DateTime(2026, 10, 18), Motivo = "Dañado", CantidadAfectada = 1, Observaciones = "Sello de seguridad roto", Responsable = "Joselito Pérez", ProductoId = 2 },
            new InformeBaja { InformeBajaId = 4, NumeroInforme = "BAJ-2026-004", FechaBaja = new DateTime(2026, 10, 22), Motivo = "Pérdida", CantidadAfectada = 4, Observaciones = "Diferencia detectada en conteo semanal", Responsable = "Joselito Pérez", ProductoId = 4 },
            new InformeBaja { InformeBajaId = 5, NumeroInforme = "BAJ-2026-005", FechaBaja = new DateTime(2026, 10, 26), Motivo = "Vencido", CantidadAfectada = 2, Observaciones = "Lote con fecha expirada en estante", Responsable = "Joselito Pérez", ProductoId = 5 }
        );

        modelBuilder.Entity<ReporteIncidente>().HasData(
            new ReporteIncidente { ReporteIncidenteId = 1, NumeroGuia = "GIA-2026-0101", FechaIncidente = new DateTime(2026, 10, 11), CantidadProducto = 10, CantidadFaltante = 2, DescripcionProblema = "Llegaron 2 botellas menos que lo indicado en guía.", CreadoPor = "Camilo Alonso", EvidenciaImagenUrl = "/images/incidente-1.jpg", ProductoId = 1 },
            new ReporteIncidente { ReporteIncidenteId = 2, NumeroGuia = "GIA-2026-0104", FechaIncidente = new DateTime(2026, 10, 14), CantidadProducto = 15, CantidadFaltante = 1, DescripcionProblema = "Caja superior golpeada en transporte.", CreadoPor = "Camilo Alonso", EvidenciaImagenUrl = "/images/incidente-2.jpg", ProductoId = 2 },
            new ReporteIncidente { ReporteIncidenteId = 3, NumeroGuia = "GIA-2026-0109", FechaIncidente = new DateTime(2026, 10, 19), CantidadProducto = 25, CantidadFaltante = 3, DescripcionProblema = "Packs desprendidos por humedad.", CreadoPor = "Joselito Pérez", EvidenciaImagenUrl = "/images/incidente-3.jpg", ProductoId = 3 },
            new ReporteIncidente { ReporteIncidenteId = 4, NumeroGuia = "GIA-2026-0115", FechaIncidente = new DateTime(2026, 10, 23), CantidadProducto = 30, CantidadFaltante = 0, DescripcionProblema = "Retraso de 2 horas en entrega, sin daños.", CreadoPor = "Camilo Alonso", EvidenciaImagenUrl = "/images/incidente-4.jpg", ProductoId = 4 },
            new ReporteIncidente { ReporteIncidenteId = 5, NumeroGuia = "GIA-2026-0120", FechaIncidente = new DateTime(2026, 10, 27), CantidadProducto = 12, CantidadFaltante = 2, DescripcionProblema = "Dos cajas aplastadas en ruta.", CreadoPor = "Joselito Pérez", EvidenciaImagenUrl = "/images/incidente-5.jpg", ProductoId = 5 }
        );

        modelBuilder.Entity<TareaCaducidad>().HasData(
            new TareaCaducidad { TareaCaducidadId = 1, Titulo = "Revisar vencimiento lote Nachos", FechaProgramada = new DateTime(2026, 12, 05), Prioridad = "Alta", Completada = false, ProductoId = 5, Eliminado = false }
        );

        modelBuilder.Entity<OrdenCompra>().HasData(
            new OrdenCompra { OrdenCompraId = 1, NumeroOrden = "OC-2026-001", FechaOrden = new DateTime(2026, 10, 05), Estado = "Liquidada", Responsable = "Joselito Pérez", TotalOrden = 7200.00m, ProveedorId = 1 },
            new OrdenCompra { OrdenCompraId = 2, NumeroOrden = "OC-2026-002", FechaOrden = new DateTime(2026, 10, 08), Estado = "Liquidada", Responsable = "Joselito Pérez", TotalOrden = 14700.00m, ProveedorId = 1 },
            new OrdenCompra { OrdenCompraId = 3, NumeroOrden = "OC-2026-003", FechaOrden = new DateTime(2026, 10, 12), Estado = "Liquidada", Responsable = "Camilo Alonso", TotalOrden = 7800.00m, ProveedorId = 2 },
            new OrdenCompra { OrdenCompraId = 4, NumeroOrden = "OC-2026-004", FechaOrden = new DateTime(2026, 10, 18), Estado = "Aprobada", Responsable = "Joselito Pérez", TotalOrden = 6600.00m, ProveedorId = 3 },
            new OrdenCompra { OrdenCompraId = 5, NumeroOrden = "OC-2026-005", FechaOrden = new DateTime(2026, 10, 25), Estado = "Pendiente", Responsable = "Camilo Alonso", TotalOrden = 5500.00m, ProveedorId = 5 }
        );

        modelBuilder.Entity<OrdenCompraDetalle>().HasData(
            new OrdenCompraDetalle { OrdenCompraDetalleId = 1, OrdenCompraId = 1, ProductoId = 1, NumeroLote = "LOT-RB-101", FechaVencimiento = new DateTime(2028, 12, 31), Cantidad = 15, CostoUnitario = 480.00m, Subtotal = 7200.00m },
            new OrdenCompraDetalle { OrdenCompraDetalleId = 2, OrdenCompraId = 2, ProductoId = 2, NumeroLote = "LOT-DJ-202", FechaVencimiento = new DateTime(2029, 06, 15), Cantidad = 6, CostoUnitario = 2450.00m, Subtotal = 14700.00m },
            new OrdenCompraDetalle { OrdenCompraDetalleId = 3, OrdenCompraId = 3, ProductoId = 3, NumeroLote = "LOT-CV-303", FechaVencimiento = new DateTime(2027, 05, 10), Cantidad = 20, CostoUnitario = 390.00m, Subtotal = 7800.00m },
            new OrdenCompraDetalle { OrdenCompraDetalleId = 4, OrdenCompraId = 4, ProductoId = 4, NumeroLote = "LOT-AG-404", FechaVencimiento = new DateTime(2027, 09, 20), Cantidad = 30, CostoUnitario = 220.00m, Subtotal = 6600.00m },
            new OrdenCompraDetalle { OrdenCompraDetalleId = 5, OrdenCompraId = 5, ProductoId = 5, NumeroLote = "LOT-NC-505", FechaVencimiento = new DateTime(2027, 03, 01), Cantidad = 10, CostoUnitario = 550.00m, Subtotal = 5500.00m }
        );

        modelBuilder.Entity<NotaDespacho>().HasData(
            new NotaDespacho { NotaDespachoId = 1, NumeroNota = "ND-2026-001", FechaEmision = new DateTime(2026, 10, 10), DireccionEntrega = "Bar Principal, Gold Club Tenares", RecibidoPor = "Carlos De Jesús", EncargadoDespacho = "Camilo Alonso", Observaciones = "Despacho turno noche", TotalDespacho = 3750.00m },
            new NotaDespacho { NotaDespachoId = 2, NumeroNota = "ND-2026-002", FechaEmision = new DateTime(2026, 10, 14), DireccionEntrega = "VIP Lounge, Gold Club Tenares", RecibidoPor = "Carlos De Jesús", EncargadoDespacho = "Camilo Alonso", Observaciones = "Entrega verificada", TotalDespacho = 7200.00m },
            new NotaDespacho { NotaDespachoId = 3, NumeroNota = "ND-2026-003", FechaEmision = new DateTime(2026, 10, 19), DireccionEntrega = "Terraza Norte, Gold Club Tenares", RecibidoPor = "Carlos De Jesús", EncargadoDespacho = "Joselito Pérez", Observaciones = "Cervezas frías", TotalDespacho = 6000.00m },
            new NotaDespacho { NotaDespachoId = 4, NumeroNota = "ND-2026-004", FechaEmision = new DateTime(2026, 10, 23), DireccionEntrega = "Cocina Central, Gold Club Tenares", RecibidoPor = "Carlos De Jesús", EncargadoDespacho = "Joselito Pérez", Observaciones = "Insumos diarios", TotalDespacho = 3800.00m },
            new NotaDespacho { NotaDespachoId = 5, NumeroNota = "ND-2026-005", FechaEmision = new DateTime(2026, 10, 27), DireccionEntrega = "Salón Eventos, Gold Club Tenares", RecibidoPor = "Carlos De Jesús", EncargadoDespacho = "Camilo Alonso", Observaciones = "Actividad fin de semana", TotalDespacho = 4500.00m }
        );

        modelBuilder.Entity<NotaDespachoDetalle>().HasData(
            new NotaDespachoDetalle { NotaDespachoDetalleId = 1, NotaDespachoId = 1, ProductoId = 1, Cantidad = 5, PrecioUnitario = 750.00m, Subtotal = 3750.00m },
            new NotaDespachoDetalle { NotaDespachoDetalleId = 2, NotaDespachoId = 2, ProductoId = 2, Cantidad = 2, PrecioUnitario = 3600.00m, Subtotal = 7200.00m },
            new NotaDespachoDetalle { NotaDespachoDetalleId = 3, NotaDespachoId = 3, ProductoId = 3, Cantidad = 10, PrecioUnitario = 600.00m, Subtotal = 6000.00m },
            new NotaDespachoDetalle { NotaDespachoDetalleId = 4, NotaDespachoId = 4, ProductoId = 4, Cantidad = 10, PrecioUnitario = 380.00m, Subtotal = 3800.00m },
            new NotaDespachoDetalle { NotaDespachoDetalleId = 5, NotaDespachoId = 5, ProductoId = 5, Cantidad = 5, PrecioUnitario = 900.00m, Subtotal = 4500.00m }
        );

        modelBuilder.Entity<MovimientoInventario>().HasData(
            new MovimientoInventario { MovimientoInventarioId = 1, FechaMovimiento = new DateTime(2026, 10, 05), TipoMovimiento = "Entrada", DocumentoReferencia = "OC-2026-001", Cantidad = 15, StockAnterior = 30, StockPosterior = 45, MontoTotal = 7200.00m, Responsable = "Joselito Pérez", ProductoId = 1 },
            new MovimientoInventario { MovimientoInventarioId = 2, FechaMovimiento = new DateTime(2026, 10, 10), TipoMovimiento = "Salida", DocumentoReferencia = "ND-2026-001", Cantidad = 5, StockAnterior = 50, StockPosterior = 45, MontoTotal = 3750.00m, Responsable = "Camilo Alonso", ProductoId = 1 },
            new MovimientoInventario { MovimientoInventarioId = 3, FechaMovimiento = new DateTime(2026, 10, 12), TipoMovimiento = "Baja", DocumentoReferencia = "BAJ-2026-001", Cantidad = 2, StockAnterior = 47, StockPosterior = 45, MontoTotal = 960.00m, Responsable = "Joselito Pérez", ProductoId = 1 },
            new MovimientoInventario { MovimientoInventarioId = 4, FechaMovimiento = new DateTime(2026, 10, 14), TipoMovimiento = "Salida", DocumentoReferencia = "ND-2026-002", Cantidad = 2, StockAnterior = 22, StockPosterior = 20, MontoTotal = 7200.00m, Responsable = "Camilo Alonso", ProductoId = 2 },
            new MovimientoInventario { MovimientoInventarioId = 5, FechaMovimiento = new DateTime(2026, 10, 19), TipoMovimiento = "Salida", DocumentoReferencia = "ND-2026-003", Cantidad = 10, StockAnterior = 70, StockPosterior = 60, MontoTotal = 6000.00m, Responsable = "Joselito Pérez", ProductoId = 3 }
        );

        modelBuilder.Entity<UsuarioSistema>().HasData(
            new UsuarioSistema { UsuarioSistemaId = 1, NombreCompleto = "Administrador GoldCrew", NombreUsuario = "admin", Clave = "1234", Rol = "Admin", FechaCreacion = new DateTime(2026, 10, 01), Activo = true },
            new UsuarioSistema { UsuarioSistemaId = 2, NombreCompleto = "Joselito Pérez", NombreUsuario = "jperez", Clave = "1234", Rol = "Almacenista", FechaCreacion = new DateTime(2026, 10, 01), Activo = true },
            new UsuarioSistema { UsuarioSistemaId = 3, NombreCompleto = "Camilo Alonso", NombreUsuario = "calonso", Clave = "1234", Rol = "Almacenista", FechaCreacion = new DateTime(2026, 10, 02), Activo = true },
            new UsuarioSistema { UsuarioSistemaId = 4, NombreCompleto = "Carlos De Jesús", NombreUsuario = "cdejesus", Clave = "1234", Rol = "Consulta", FechaCreacion = new DateTime(2026, 10, 03), Activo = true },
            new UsuarioSistema { UsuarioSistemaId = 5, NombreCompleto = "Auditoría Contable", NombreUsuario = "auditor", Clave = "1234", Rol = "Consulta", FechaCreacion = new DateTime(2026, 10, 04), Activo = true }
        );
    }
}