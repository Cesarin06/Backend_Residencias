using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificacionesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notificaciones",
                columns: table => new
                {
                    notificacion_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    movimiento_id = table.Column<int>(type: "int", nullable: false),
                    usuario_remitente_id = table.Column<int>(type: "int", nullable: false),
                    departamento_destino_id = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fecha_creacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    fecha_confirmacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    mensaje = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notificaciones", x => x.notificacion_id);
                    table.ForeignKey(
                        name: "FK_notificaciones_departamentos_departamento_destino_id",
                        column: x => x.departamento_destino_id,
                        principalTable: "departamentos",
                        principalColumn: "departamento_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notificaciones_movimientos_inventario_movimiento_id",
                        column: x => x.movimiento_id,
                        principalTable: "movimientos_inventario",
                        principalColumn: "movimiento_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notificaciones_usuarios_usuario_remitente_id",
                        column: x => x.usuario_remitente_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_notificaciones_departamento_destino_id",
                table: "notificaciones",
                column: "departamento_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_notificaciones_movimiento_id",
                table: "notificaciones",
                column: "movimiento_id");

            migrationBuilder.CreateIndex(
                name: "IX_notificaciones_usuario_remitente_id",
                table: "notificaciones",
                column: "usuario_remitente_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notificaciones");
        }
    }
}
