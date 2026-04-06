using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCalificacionesYHorario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Horarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Dia = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HoraInicio = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    MateriaId = table.Column<int>(type: "int", nullable: false),
                    Aula = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Docente = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Horarios_Materias_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "Materias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Inscripciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    MateriaId = table.Column<int>(type: "int", nullable: false),
                    Calificacion1 = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Calificacion2 = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Calificacion3 = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    CalificacionFinal = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscripciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscripciones_Materias_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "Materias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscripciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Horarios",
                columns: new[] { "Id", "Aula", "Dia", "Docente", "HoraFin", "HoraInicio", "MateriaId" },
                values: new object[,]
                {
                    { 1, "Aula 101", "Lunes", "Dr. Roberto Sánchez", new TimeOnly(20, 0, 0), new TimeOnly(19, 0, 0), 1 },
                    { 2, "Lab. 201", "Lunes", "Ing. Laura Vega", new TimeOnly(21, 0, 0), new TimeOnly(20, 0, 0), 8 },
                    { 3, "Aula 305", "Lunes", "Mtra. Ana Torres", new TimeOnly(22, 0, 0), new TimeOnly(21, 0, 0), 13 },
                    { 4, "Aula 102", "Martes", "Dr. Miguel Ríos", new TimeOnly(20, 0, 0), new TimeOnly(19, 0, 0), 5 },
                    { 5, "Aula 103", "Martes", "Mtra. Patricia Luna", new TimeOnly(21, 0, 0), new TimeOnly(20, 0, 0), 3 },
                    { 6, "Aula 204", "Martes", "Lic. Jorge Morales", new TimeOnly(22, 0, 0), new TimeOnly(21, 0, 0), 12 },
                    { 7, "Aula 101", "Miércoles", "Dr. Roberto Sánchez", new TimeOnly(20, 0, 0), new TimeOnly(19, 0, 0), 1 },
                    { 8, "Lab. 105", "Miércoles", "Dra. Carmen Flores", new TimeOnly(21, 0, 0), new TimeOnly(20, 0, 0), 7 },
                    { 9, "Aula 305", "Miércoles", "Mtra. Ana Torres", new TimeOnly(22, 0, 0), new TimeOnly(21, 0, 0), 13 },
                    { 10, "Aula 102", "Jueves", "Dr. Miguel Ríos", new TimeOnly(20, 0, 0), new TimeOnly(19, 0, 0), 5 },
                    { 11, "Lab. 201", "Jueves", "Ing. Laura Vega", new TimeOnly(21, 0, 0), new TimeOnly(20, 0, 0), 8 },
                    { 12, "Aula 103", "Jueves", "Mtra. Patricia Luna", new TimeOnly(22, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 13, "Aula 101", "Viernes", "Dr. Roberto Sánchez", new TimeOnly(20, 0, 0), new TimeOnly(19, 0, 0), 1 },
                    { 14, "Lab. 105", "Viernes", "Dra. Carmen Flores", new TimeOnly(21, 0, 0), new TimeOnly(20, 0, 0), 7 },
                    { 15, "Aula 204", "Viernes", "Lic. Jorge Morales", new TimeOnly(22, 0, 0), new TimeOnly(21, 0, 0), 12 }
                });

            migrationBuilder.InsertData(
                table: "Inscripciones",
                columns: new[] { "Id", "Calificacion1", "Calificacion2", "Calificacion3", "CalificacionFinal", "MateriaId", "UsuarioId" },
                values: new object[,]
                {
                    { 1, 8.5m, 9.0m, 8.0m, 8.5m, 1, 2 },
                    { 2, 9.0m, 9.5m, 9.0m, 9.2m, 3, 2 },
                    { 3, 7.5m, 8.0m, 7.0m, 7.5m, 5, 2 },
                    { 4, 6.5m, 7.5m, 7.0m, 7.0m, 7, 2 },
                    { 5, 9.5m, 10.0m, 9.5m, 9.7m, 8, 2 },
                    { 6, 8.0m, 8.5m, 9.0m, 8.5m, 12, 2 },
                    { 7, 8.0m, 7.5m, 8.5m, 8.0m, 13, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_MateriaId",
                table: "Horarios",
                column: "MateriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_MateriaId",
                table: "Inscripciones",
                column: "MateriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_UsuarioId",
                table: "Inscripciones",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Horarios");

            migrationBuilder.DropTable(
                name: "Inscripciones");
        }
    }
}
