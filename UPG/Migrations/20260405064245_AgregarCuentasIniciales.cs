using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCuentasIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Email", "Nombre", "Password", "Rol" },
                values: new object[,]
                {
                    { 2, "alumno@upg.edu.mx", "Juan Pérez López", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 3, "maestro@upg.edu.mx", "Dra. María González", "f3741ea13474119a2ab952002aa8e310aef68bde0b8fe061bc41e106ab22710e", "Docente" },
                    { 4, "administrativo@upg.edu.mx", "Carlos Ramírez", "6411e8dd2ad2c7d5dcf81ca37e84f2bedc926fd94cf9c95602efd7476a564148", "Administrativo" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
