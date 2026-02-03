using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DB_TIENDA",
                columns: table => new
                {
                    ID_TIENDA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SUCURSAL = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    DIRECCION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DB_TIENDA", x => x.ID_TIENDA);
                });

            migrationBuilder.CreateTable(
                name: "DB_USUARIOS",
                columns: table => new
                {
                    ID_USUARIO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USUARIO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PASSWORD_HASH = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ROL = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, comment: "Administrador/Cliente")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DB_USUARIOS", x => x.ID_USUARIO);
                });

            migrationBuilder.CreateTable(
                name: "DB_ARTICULOS",
                columns: table => new
                {
                    ID_ARTICULO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CODIGO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DESCRIPCION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PRECIO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IMAGEN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    STOCK = table.Column<int>(type: "int", nullable: false),
                    ID_TIENDA = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DB_ARTICULOS", x => x.ID_ARTICULO);
                    table.ForeignKey(
                        name: "FK_DB_ARTICULOS_DB_TIENDA_ID_TIENDA",
                        column: x => x.ID_TIENDA,
                        principalTable: "DB_TIENDA",
                        principalColumn: "ID_TIENDA",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DB_CLIENTES",
                columns: table => new
                {
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APELLIDO_P = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APELLIDO_M = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DIRECCION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ID_USUARIO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DB_CLIENTES", x => x.ID_CLIENTE);
                    table.ForeignKey(
                        name: "FK_DB_CLIENTES_DB_USUARIOS_ID_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "DB_USUARIOS",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DB_CLIENTES_ARTICULOS",
                columns: table => new
                {
                    ID_CLIENTE_ARTICULO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: false),
                    ID_ARTICULO = table.Column<int>(type: "int", nullable: false),
                    CANTIDAD = table.Column<int>(type: "int", nullable: false),
                    FECHA = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ESTATUS_VENTA = table.Column<bool>(type: "bit", nullable: false, comment: "1 - Vendida, 0 - Pendiente")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DB_CLIENTES_ARTICULOS", x => x.ID_CLIENTE_ARTICULO);
                    table.ForeignKey(
                        name: "FK_DB_CLIENTES_ARTICULOS_DB_ARTICULOS_ID_ARTICULO",
                        column: x => x.ID_ARTICULO,
                        principalTable: "DB_ARTICULOS",
                        principalColumn: "ID_ARTICULO",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DB_CLIENTES_ARTICULOS_DB_CLIENTES_ID_CLIENTE",
                        column: x => x.ID_CLIENTE,
                        principalTable: "DB_CLIENTES",
                        principalColumn: "ID_CLIENTE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DB_USUARIOS",
                columns: new[] { "ID_USUARIO", "PASSWORD_HASH", "ROL", "USUARIO" },
                values: new object[] { 1, "AQAAAAIAAYagAAAAEEE4haCbKI1R7SN5UbdICbTgoPX8fMEMhwbjQwpdHo/op3roR3HiiuzksY6S/DlDfA==", "Administrador", "Administrador" });

            migrationBuilder.CreateIndex(
                name: "IX_DB_ARTICULOS_CODIGO_ID_TIENDA",
                table: "DB_ARTICULOS",
                columns: new[] { "CODIGO", "ID_TIENDA" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DB_ARTICULOS_ID_TIENDA",
                table: "DB_ARTICULOS",
                column: "ID_TIENDA");

            migrationBuilder.CreateIndex(
                name: "IX_DB_CLIENTES_ID_USUARIO",
                table: "DB_CLIENTES",
                column: "ID_USUARIO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DB_CLIENTES_ARTICULOS_ID_ARTICULO",
                table: "DB_CLIENTES_ARTICULOS",
                column: "ID_ARTICULO");

            migrationBuilder.CreateIndex(
                name: "IX_DB_CLIENTES_ARTICULOS_ID_CLIENTE",
                table: "DB_CLIENTES_ARTICULOS",
                column: "ID_CLIENTE");

            migrationBuilder.CreateIndex(
                name: "IX_DB_TIENDA_SUCURSAL_DIRECCION",
                table: "DB_TIENDA",
                columns: new[] { "SUCURSAL", "DIRECCION" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DB_USUARIOS_USUARIO",
                table: "DB_USUARIOS",
                column: "USUARIO",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DB_CLIENTES_ARTICULOS");

            migrationBuilder.DropTable(
                name: "DB_ARTICULOS");

            migrationBuilder.DropTable(
                name: "DB_CLIENTES");

            migrationBuilder.DropTable(
                name: "DB_TIENDA");

            migrationBuilder.DropTable(
                name: "DB_USUARIOS");
        }
    }
}
