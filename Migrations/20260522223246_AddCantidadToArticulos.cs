using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCantidadToArticulos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cantidad",
                table: "movimientos_inventario",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "estado_movimiento",
                table: "movimientos_inventario",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "stock_resultante",
                table: "movimientos_inventario",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "cantidad",
                table: "articulos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cantidad",
                table: "movimientos_inventario");

            migrationBuilder.DropColumn(
                name: "estado_movimiento",
                table: "movimientos_inventario");

            migrationBuilder.DropColumn(
                name: "stock_resultante",
                table: "movimientos_inventario");

            migrationBuilder.DropColumn(
                name: "cantidad",
                table: "articulos");
        }
    }
}
