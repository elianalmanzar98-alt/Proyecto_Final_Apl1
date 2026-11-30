using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RegistroInventario.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTareaCaducidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TareasCaducidades",
                columns: table => new
                {
                    TareaCaducidadId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titulo = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    FechaProgramada = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Prioridad = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Completada = table.Column<bool>(type: "INTEGER", nullable: false),
                    ProductoId = table.Column<int>(type: "INTEGER", nullable: true),
                    Eliminado = table.Column<bool>(type: "INTEGER", nullable: false)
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
                table: "TareasCaducidades",
                columns: new[] { "TareaCaducidadId", "Completada", "Eliminado", "FechaProgramada", "Prioridad", "ProductoId", "Titulo" },
                values: new object[] { 1, false, false, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alta", 5, "Revisar vencimiento lote Nachos" });

            migrationBuilder.CreateIndex(
                name: "IX_TareasCaducidades_ProductoId",
                table: "TareasCaducidades",
                column: "ProductoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TareasCaducidades");
        }
    }
}
