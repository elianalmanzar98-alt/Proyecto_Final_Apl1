using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RegistroInventario.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.CategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "NotasDespacho",
                columns: table => new
                {
                    NotaDespachoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroNota = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DireccionEntrega = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RecibidoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EncargadoDespacho = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TotalDespacho = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotasDespacho", x => x.NotaDespachoId);
                });

            migrationBuilder.CreateTable(
                name: "Proveedores",
                columns: table => new
                {
                    ProveedorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Rnc = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedores", x => x.ProveedorId);
                });

            migrationBuilder.CreateTable(
                name: "UbicacionesAlmacen",
                columns: table => new
                {
                    UbicacionAlmacenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Zona = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CapacidadMaxima = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ocupada = table.Column<bool>(type: "bit", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UbicacionesAlmacen", x => x.UbicacionAlmacenId);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosSistema",
                columns: table => new
                {
                    UsuarioSistemaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Clave = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosSistema", x => x.UsuarioSistemaId);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesCompra",
                columns: table => new
                {
                    OrdenCompraId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroOrden = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaOrden = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Responsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TotalOrden = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesCompra", x => x.OrdenCompraId);
                    table.ForeignKey(
                        name: "FK_OrdenesCompra_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "ProveedorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PrecioCompra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockActual = table.Column<int>(type: "int", nullable: false),
                    StockMinimo = table.Column<int>(type: "int", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    UbicacionAlmacenId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.ProductoId);
                    table.ForeignKey(
                        name: "FK_Productos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productos_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "ProveedorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productos_UbicacionesAlmacen_UbicacionAlmacenId",
                        column: x => x.UbicacionAlmacenId,
                        principalTable: "UbicacionesAlmacen",
                        principalColumn: "UbicacionAlmacenId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "InformesBaja",
                columns: table => new
                {
                    InformeBajaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroInforme = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CantidadAfectada = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Responsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformesBaja", x => x.InformeBajaId);
                    table.ForeignKey(
                        name: "FK_InformesBaja_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosInventario",
                columns: table => new
                {
                    MovimientoInventarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaMovimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoMovimiento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DocumentoReferencia = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    StockAnterior = table.Column<int>(type: "int", nullable: false),
                    StockPosterior = table.Column<int>(type: "int", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Responsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosInventario", x => x.MovimientoInventarioId);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotaDespachoDetalles",
                columns: table => new
                {
                    NotaDespachoDetalleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotaDespachoId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaDespachoDetalles", x => x.NotaDespachoDetalleId);
                    table.ForeignKey(
                        name: "FK_NotaDespachoDetalles_NotasDespacho_NotaDespachoId",
                        column: x => x.NotaDespachoId,
                        principalTable: "NotasDespacho",
                        principalColumn: "NotaDespachoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotaDespachoDetalles_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenCompraDetalles",
                columns: table => new
                {
                    OrdenCompraDetalleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenCompraId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    NumeroLote = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    FechaVencimiento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenCompraDetalles", x => x.OrdenCompraDetalleId);
                    table.ForeignKey(
                        name: "FK_OrdenCompraDetalles_OrdenesCompra_OrdenCompraId",
                        column: x => x.OrdenCompraId,
                        principalTable: "OrdenesCompra",
                        principalColumn: "OrdenCompraId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenCompraDetalles_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportesIncidentes",
                columns: table => new
                {
                    ReporteIncidenteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroGuia = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FechaIncidente = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CantidadProducto = table.Column<int>(type: "int", nullable: false),
                    CantidadFaltante = table.Column<int>(type: "int", nullable: false),
                    DescripcionProblema = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EvidenciaImagenUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportesIncidentes", x => x.ReporteIncidenteId);
                    table.ForeignKey(
                        name: "FK_ReportesIncidentes_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TareasCaducidades",
                columns: table => new
                {
                    TareaCaducidadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Prioridad = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Completada = table.Column<bool>(type: "bit", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: true),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareasCaducidades", x => x.TareaCaducidadId);
                    table.ForeignKey(
                        name: "FK_TareasCaducidades_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId");
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "CategoriaId", "Activa", "Descripcion", "Eliminado", "FechaRegistro", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Bebidas destiladas y licores añejos", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rones y Destilados" },
                    { 2, true, "Cervezas nacionales, artesanales y maltas", false, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cervezas y Maltas" },
                    { 3, true, "Aguas embotelladas, jugos y refrescos", false, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aguas y Refrescos" },
                    { 4, true, "Hielo, sorbetes, servilletas y cristalería", false, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Insumos de Bar" },
                    { 5, true, "Pica-pollo, maní, papas y picaderas", false, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Snacks y Aperitivos" }
                });

            migrationBuilder.InsertData(
                table: "NotasDespacho",
                columns: new[] { "NotaDespachoId", "DireccionEntrega", "Eliminado", "EncargadoDespacho", "FechaEmision", "NumeroNota", "Observaciones", "RecibidoPor", "TotalDespacho" },
                values: new object[,]
                {
                    { 1, "Bar Principal, Gold Club Tenares", false, "Camilo Alonso", new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ND-2026-001", "Despacho turno noche", "Carlos De Jesús", 3750.00m },
                    { 2, "VIP Lounge, Gold Club Tenares", false, "Camilo Alonso", new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "ND-2026-002", "Entrega verificada", "Carlos De Jesús", 7200.00m },
                    { 3, "Terraza Norte, Gold Club Tenares", false, "Joselito Pérez", new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "ND-2026-003", "Cervezas frías", "Carlos De Jesús", 6000.00m },
                    { 4, "Cocina Central, Gold Club Tenares", false, "Joselito Pérez", new DateTime(2026, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "ND-2026-004", "Insumos diarios", "Carlos De Jesús", 3800.00m },
                    { 5, "Salón Eventos, Gold Club Tenares", false, "Camilo Alonso", new DateTime(2026, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "ND-2026-005", "Actividad fin de semana", "Carlos De Jesús", 4500.00m }
                });

            migrationBuilder.InsertData(
                table: "Proveedores",
                columns: new[] { "ProveedorId", "Activo", "Correo", "Direccion", "Eliminado", "FechaRegistro", "Nombre", "Rnc", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "ventas@distnorte.do", "Av. Libertad #45, Tenares", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Distribuidora Norte SRL", "131-45892-1", "809-587-1120" },
                    { 2, true, "pedidos@cervcibao.do", "Carr. Duarte Km 5, SFM", false, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cervecería del Cibao", "101-88940-3", "809-244-8890" },
                    { 3, true, "logistica@aguasvalle.do", "C/ Duarte #19, Tenares", false, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aguas y Bebidas del Valle", "130-99210-7", "809-587-4431" },
                    { 4, true, "contacto@sumigastro.do", "Av. Colón #88, La Vega", false, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suministros Gastronómicos RD", "132-11450-9", "809-725-3310" },
                    { 5, true, "ordenes@picaderascaribe.do", "C/ 27 de Febrero #12, Tenares", false, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Picaderas y Más Caribe", "131-77631-2", "809-587-9012" }
                });

            migrationBuilder.InsertData(
                table: "UbicacionesAlmacen",
                columns: new[] { "UbicacionAlmacenId", "CapacidadMaxima", "Codigo", "Eliminado", "FechaCreacion", "Ocupada", "Zona" },
                values: new object[,]
                {
                    { 1, 200, "AL-01", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Anaquel Principal Licores" },
                    { 2, 500, "BI-02", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Cámara Fría / Bebidas" },
                    { 3, 300, "AL-03", false, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Estante Seco Aperitivos" },
                    { 4, 250, "BI-04", false, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Zona de Insumos y Bar" },
                    { 5, 400, "A2-01", false, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Tarima de Reposición" }
                });

            migrationBuilder.InsertData(
                table: "UsuariosSistema",
                columns: new[] { "UsuarioSistemaId", "Activo", "Clave", "Eliminado", "FechaCreacion", "NombreCompleto", "NombreUsuario", "Rol" },
                values: new object[,]
                {
                    { 1, true, "1234", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Administrador GoldCrew", "admin", "Admin" },
                    { 2, true, "1234", false, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Joselito Pérez", "jperez", "Almacenista" },
                    { 3, true, "1234", false, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Camilo Alonso", "calonso", "Almacenista" },
                    { 4, true, "1234", false, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos De Jesús", "cdejesus", "Consulta" },
                    { 5, true, "1234", false, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Auditoría Contable", "auditor", "Consulta" }
                });

            migrationBuilder.InsertData(
                table: "OrdenesCompra",
                columns: new[] { "OrdenCompraId", "Eliminado", "Estado", "FechaOrden", "NumeroOrden", "ProveedorId", "Responsable", "TotalOrden" },
                values: new object[,]
                {
                    { 1, false, "Liquidada", new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "OC-2026-001", 1, "Joselito Pérez", 7200.00m },
                    { 2, false, "Liquidada", new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "OC-2026-002", 1, "Joselito Pérez", 14700.00m },
                    { 3, false, "Liquidada", new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "OC-2026-003", 2, "Camilo Alonso", 7800.00m },
                    { 4, false, "Aprobada", new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "OC-2026-004", 3, "Joselito Pérez", 6600.00m },
                    { 5, false, "Pendiente", new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "OC-2026-005", 5, "Camilo Alonso", 5500.00m }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "ProductoId", "Activo", "CategoriaId", "Codigo", "Eliminado", "FechaIngreso", "FechaVencimiento", "ImagenUrl", "Nombre", "PrecioCompra", "PrecioVenta", "ProveedorId", "StockActual", "StockMinimo", "UbicacionAlmacenId", "UnidadMedida" },
                values: new object[,]
                {
                    { 1, true, 1, "5678-RB", false, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2028, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/ron-barcelo.jpg", "Ron Barceló Añejo 750ml", 480.00m, 750.00m, 1, 45, 15, 1, "Botella" },
                    { 2, true, 1, "8807-TDJ", false, new DateTime(2026, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2029, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/tequila-dj70.jpg", "Tequila Don Julio 70 750ml", 2450.00m, 3600.00m, 1, 20, 8, 1, "Botella" },
                    { 3, true, 2, "1001-CERV", false, new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/cerveza-pack.jpg", "Cerveza Fría Artesanal Pack 6", 390.00m, 600.00m, 2, 60, 20, 2, "Pack" },
                    { 4, true, 3, "2040-AGUA", false, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/agua-valle.jpg", "Agua Purificada Valle 24x500ml", 220.00m, 380.00m, 3, 80, 25, 2, "Caja" },
                    { 5, true, 5, "3090-NACH", false, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/nachos-dip.jpg", "Nachos y Dip Familiar", 550.00m, 900.00m, 5, 30, 10, 3, "Caja" }
                });

            migrationBuilder.InsertData(
                table: "InformesBaja",
                columns: new[] { "InformeBajaId", "CantidadAfectada", "Eliminado", "FechaBaja", "Motivo", "NumeroInforme", "Observaciones", "ProductoId", "Responsable" },
                values: new object[,]
                {
                    { 1, 2, false, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dañado", "BAJ-2026-001", "Botella fisurada durante descarga", 1, "Joselito Pérez" },
                    { 2, 3, false, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Merma", "BAJ-2026-002", "Empaque húmedo en cámara", 3, "Joselito Pérez" },
                    { 3, 1, false, new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dañado", "BAJ-2026-003", "Sello de seguridad roto", 2, "Joselito Pérez" },
                    { 4, 4, false, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pérdida", "BAJ-2026-004", "Diferencia detectada en conteo semanal", 4, "Joselito Pérez" },
                    { 5, 2, false, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vencido", "BAJ-2026-005", "Lote con fecha expirada en estante", 5, "Joselito Pérez" }
                });

            migrationBuilder.InsertData(
                table: "MovimientosInventario",
                columns: new[] { "MovimientoInventarioId", "Cantidad", "DocumentoReferencia", "Eliminado", "FechaMovimiento", "MontoTotal", "ProductoId", "Responsable", "StockAnterior", "StockPosterior", "TipoMovimiento" },
                values: new object[,]
                {
                    { 1, 15, "OC-2026-001", false, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 7200.00m, 1, "Joselito Pérez", 30, 45, "Entrada" },
                    { 2, 5, "ND-2026-001", false, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3750.00m, 1, "Camilo Alonso", 50, 45, "Salida" },
                    { 3, 2, "BAJ-2026-001", false, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 960.00m, 1, "Joselito Pérez", 47, 45, "Baja" },
                    { 4, 2, "ND-2026-002", false, new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 7200.00m, 2, "Camilo Alonso", 22, 20, "Salida" },
                    { 5, 10, "ND-2026-003", false, new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 6000.00m, 3, "Joselito Pérez", 70, 60, "Salida" }
                });

            migrationBuilder.InsertData(
                table: "NotaDespachoDetalles",
                columns: new[] { "NotaDespachoDetalleId", "Cantidad", "NotaDespachoId", "PrecioUnitario", "ProductoId", "Subtotal" },
                values: new object[,]
                {
                    { 1, 5, 1, 750.00m, 1, 3750.00m },
                    { 2, 2, 2, 3600.00m, 2, 7200.00m },
                    { 3, 10, 3, 600.00m, 3, 6000.00m },
                    { 4, 10, 4, 380.00m, 4, 3800.00m },
                    { 5, 5, 5, 900.00m, 5, 4500.00m }
                });

            migrationBuilder.InsertData(
                table: "OrdenCompraDetalles",
                columns: new[] { "OrdenCompraDetalleId", "Cantidad", "CostoUnitario", "FechaVencimiento", "NumeroLote", "OrdenCompraId", "ProductoId", "Subtotal" },
                values: new object[,]
                {
                    { 1, 15, 480.00m, new DateTime(2028, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-RB-101", 1, 1, 7200.00m },
                    { 2, 6, 2450.00m, new DateTime(2029, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-DJ-202", 2, 2, 14700.00m },
                    { 3, 20, 390.00m, new DateTime(2027, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-CV-303", 3, 3, 7800.00m },
                    { 4, 30, 220.00m, new DateTime(2027, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-AG-404", 4, 4, 6600.00m },
                    { 5, 10, 550.00m, new DateTime(2027, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LOT-NC-505", 5, 5, 5500.00m }
                });

            migrationBuilder.InsertData(
                table: "ReportesIncidentes",
                columns: new[] { "ReporteIncidenteId", "CantidadFaltante", "CantidadProducto", "CreadoPor", "DescripcionProblema", "Eliminado", "EvidenciaImagenUrl", "FechaIncidente", "NumeroGuia", "ProductoId" },
                values: new object[,]
                {
                    { 1, 2, 10, "Camilo Alonso", "Llegaron 2 botellas menos que lo indicado en guía.", false, "/images/incidente-1.jpg", new DateTime(2026, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "GIA-2026-0101", 1 },
                    { 2, 1, 15, "Camilo Alonso", "Caja superior golpeada en transporte.", false, "/images/incidente-2.jpg", new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "GIA-2026-0104", 2 },
                    { 3, 3, 25, "Joselito Pérez", "Packs desprendidos por humedad.", false, "/images/incidente-3.jpg", new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "GIA-2026-0109", 3 },
                    { 4, 0, 30, "Camilo Alonso", "Retraso de 2 horas en entrega, sin daños.", false, "/images/incidente-4.jpg", new DateTime(2026, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "GIA-2026-0115", 4 },
                    { 5, 2, 12, "Joselito Pérez", "Dos cajas aplastadas en ruta.", false, "/images/incidente-5.jpg", new DateTime(2026, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "GIA-2026-0120", 5 }
                });

            migrationBuilder.InsertData(
                table: "TareasCaducidades",
                columns: new[] { "TareaCaducidadId", "Completada", "Eliminado", "FechaProgramada", "Prioridad", "ProductoId", "Titulo" },
                values: new object[] { 1, false, false, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alta", 5, "Revisar vencimiento lote Nachos" });

            migrationBuilder.CreateIndex(
                name: "IX_InformesBaja_ProductoId",
                table: "InformesBaja",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_ProductoId",
                table: "MovimientosInventario",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_NotaDespachoDetalles_NotaDespachoId",
                table: "NotaDespachoDetalles",
                column: "NotaDespachoId");

            migrationBuilder.CreateIndex(
                name: "IX_NotaDespachoDetalles_ProductoId",
                table: "NotaDespachoDetalles",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompraDetalles_OrdenCompraId",
                table: "OrdenCompraDetalles",
                column: "OrdenCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompraDetalles_ProductoId",
                table: "OrdenCompraDetalles",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompra_ProveedorId",
                table: "OrdenesCompra",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Codigo",
                table: "Productos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProveedorId",
                table: "Productos",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_UbicacionAlmacenId",
                table: "Productos",
                column: "UbicacionAlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportesIncidentes_ProductoId",
                table: "ReportesIncidentes",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_TareasCaducidades_ProductoId",
                table: "TareasCaducidades",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_UbicacionesAlmacen_Codigo",
                table: "UbicacionesAlmacen",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosSistema_NombreUsuario",
                table: "UsuariosSistema",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InformesBaja");

            migrationBuilder.DropTable(
                name: "MovimientosInventario");

            migrationBuilder.DropTable(
                name: "NotaDespachoDetalles");

            migrationBuilder.DropTable(
                name: "OrdenCompraDetalles");

            migrationBuilder.DropTable(
                name: "ReportesIncidentes");

            migrationBuilder.DropTable(
                name: "TareasCaducidades");

            migrationBuilder.DropTable(
                name: "UsuariosSistema");

            migrationBuilder.DropTable(
                name: "NotasDespacho");

            migrationBuilder.DropTable(
                name: "OrdenesCompra");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Proveedores");

            migrationBuilder.DropTable(
                name: "UbicacionesAlmacen");
        }
    }
}
