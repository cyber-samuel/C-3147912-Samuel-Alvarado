using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chocofreso.Migrations
{
    /// <inheritdoc />
    public partial class ClientesConUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Agregar columna UserId a Cliente
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Clientes",
                type: "nvarchar(450)",
                nullable: true);

            // Relación Cliente → AspNetUsers
            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_AspNetUsers_UserId",
                table: "Clientes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Agregar columna UserId a Empleado
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Empleados",
                type: "nvarchar(450)",
                nullable: true);

            // Relación Empleado → AspNetUsers
            migrationBuilder.AddForeignKey(
                name: "FK_Empleados_AspNetUsers_UserId",
                table: "Empleados",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_AspNetUsers_UserId",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Empleados_AspNetUsers_UserId",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Empleados");
        }

    }
}
