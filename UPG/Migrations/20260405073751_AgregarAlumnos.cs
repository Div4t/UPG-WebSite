using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAlumnos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Email", "Nombre", "Password", "Rol" },
                values: new object[,]
                {
                    { 5, "ana.garcia@upg.edu.mx", "Ana García Martínez", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 6, "luis.hernandez@upg.edu.mx", "Luis Hernández Torres", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 7, "maria.rodriguez@upg.edu.mx", "María Rodríguez López", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 8, "carlos.martinez@upg.edu.mx", "Carlos Martínez Sánchez", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 9, "sofia.lopez@upg.edu.mx", "Sofía López Ramírez", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 10, "diego.perez@upg.edu.mx", "Diego Pérez González", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 11, "valentina.torres@upg.edu.mx", "Valentina Torres Cruz", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 12, "miguel.sanchez@upg.edu.mx", "Miguel Sánchez Flores", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 13, "isabella.ramirez@upg.edu.mx", "Isabella Ramírez Vega", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" },
                    { 14, "sebastian.gonzalez@upg.edu.mx", "Sebastián González Luna", "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0", "Alumno" }
                });

            migrationBuilder.InsertData(
                table: "Inscripciones",
                columns: new[] { "Id", "Calificacion1", "Calificacion2", "Calificacion3", "CalificacionFinal", "MateriaId", "UsuarioId" },
                values: new object[,]
                {
                    { 8, 9.5m, 9.0m, 9.5m, 9.3m, 1, 5 },
                    { 9, 10.0m, 9.5m, 9.5m, 9.7m, 3, 5 },
                    { 10, 9.0m, 9.5m, 10.0m, 9.5m, 8, 5 },
                    { 11, 8.5m, 9.0m, 9.0m, 8.8m, 12, 5 },
                    { 12, 9.0m, 8.5m, 9.0m, 8.8m, 13, 5 },
                    { 13, 6.0m, 5.5m, 6.5m, 6.0m, 1, 6 },
                    { 14, 7.0m, 6.5m, 7.5m, 7.0m, 5, 6 },
                    { 15, 8.0m, 7.5m, 8.0m, 7.8m, 7, 6 },
                    { 16, 7.5m, 8.0m, 7.0m, 7.5m, 8, 6 },
                    { 17, 6.5m, 7.0m, 6.0m, 6.5m, 13, 6 },
                    { 18, 8.0m, 8.5m, 7.5m, 8.0m, 1, 7 },
                    { 19, 7.5m, 8.0m, 8.5m, 8.0m, 3, 7 },
                    { 20, 9.0m, 8.5m, 9.0m, 8.8m, 7, 7 },
                    { 21, 9.5m, 9.0m, 9.5m, 9.3m, 12, 7 },
                    { 22, 10.0m, 9.5m, 10.0m, 9.8m, 13, 7 },
                    { 23, 5.0m, 6.0m, 5.5m, 5.5m, 1, 8 },
                    { 24, 6.5m, 7.0m, 6.0m, 6.5m, 5, 8 },
                    { 25, 8.5m, 9.0m, 8.0m, 8.5m, 8, 8 },
                    { 26, 7.0m, 7.5m, 8.0m, 7.5m, 12, 8 },
                    { 27, 7.5m, 7.0m, 8.0m, 7.5m, 13, 8 },
                    { 28, 9.0m, 9.5m, 9.0m, 9.2m, 1, 9 },
                    { 29, 8.5m, 9.0m, 8.5m, 8.7m, 3, 9 },
                    { 30, 9.5m, 9.0m, 9.5m, 9.3m, 5, 9 },
                    { 31, 8.0m, 8.5m, 9.0m, 8.5m, 8, 9 },
                    { 32, 9.0m, 9.5m, 9.0m, 9.2m, 13, 9 },
                    { 33, 7.0m, 7.5m, 6.5m, 7.0m, 1, 10 },
                    { 34, 6.0m, 6.5m, 7.0m, 6.5m, 3, 10 },
                    { 35, 7.5m, 8.0m, 7.0m, 7.5m, 7, 10 },
                    { 36, 8.0m, 7.5m, 8.5m, 8.0m, 12, 10 },
                    { 37, 7.0m, 8.0m, 7.5m, 7.5m, 13, 10 },
                    { 38, 10.0m, 9.5m, 10.0m, 9.8m, 1, 11 },
                    { 39, 9.5m, 10.0m, 9.5m, 9.7m, 3, 11 },
                    { 40, 9.0m, 9.5m, 10.0m, 9.5m, 5, 11 },
                    { 41, 10.0m, 10.0m, 9.5m, 9.8m, 8, 11 },
                    { 42, 9.5m, 9.0m, 9.5m, 9.3m, 12, 11 },
                    { 43, 6.5m, 7.0m, 6.0m, 6.5m, 1, 12 },
                    { 44, 7.5m, 7.0m, 8.0m, 7.5m, 5, 12 },
                    { 45, 8.0m, 8.5m, 7.5m, 8.0m, 7, 12 },
                    { 46, 9.0m, 8.5m, 9.0m, 8.8m, 8, 12 },
                    { 47, 7.0m, 7.5m, 8.0m, 7.5m, 13, 12 },
                    { 48, 8.5m, 8.0m, 9.0m, 8.5m, 1, 13 },
                    { 49, 9.0m, 8.5m, 9.5m, 9.0m, 3, 13 },
                    { 50, 7.5m, 8.0m, 7.0m, 7.5m, 7, 13 },
                    { 51, 8.0m, 9.0m, 8.5m, 8.5m, 12, 13 },
                    { 52, 9.5m, 9.0m, 9.0m, 9.2m, 13, 13 },
                    { 53, 7.0m, 6.5m, 7.5m, 7.0m, 1, 14 },
                    { 54, 5.5m, 6.0m, 5.0m, 5.5m, 5, 14 },
                    { 55, 8.0m, 7.5m, 8.5m, 8.0m, 8, 14 },
                    { 56, 7.5m, 8.0m, 7.0m, 7.5m, 12, 14 },
                    { 57, 6.0m, 7.0m, 6.5m, 6.5m, 13, 14 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Inscripciones",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 14);
        }
    }
}
