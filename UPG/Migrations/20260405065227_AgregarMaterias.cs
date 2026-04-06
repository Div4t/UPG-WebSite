using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMaterias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Clave = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Area = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Creditos = table.Column<int>(type: "int", nullable: false),
                    HorasSemanales = table.Column<int>(type: "int", nullable: false),
                    Semestre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materias", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Materias",
                columns: new[] { "Id", "Area", "Clave", "Creditos", "Descripcion", "HorasSemanales", "Nombre", "Semestre" },
                values: new object[,]
                {
                    { 1, "Ciencias Básicas", "MAT101", 8, "Límites, derivadas y sus aplicaciones.", 5, "Cálculo Diferencial", "1° Semestre" },
                    { 2, "Ciencias Básicas", "MAT102", 8, "Integración y sus aplicaciones.", 5, "Cálculo Integral", "2° Semestre" },
                    { 3, "Ciencias Básicas", "MAT103", 7, "Vectores, matrices y transformaciones lineales.", 4, "Álgebra Lineal", "1° Semestre" },
                    { 4, "Ciencias Básicas", "MAT104", 7, "Análisis de datos, distribuciones y probabilidad.", 4, "Estadística y Probabilidad", "3° Semestre" },
                    { 5, "Ciencias Básicas", "FIS101", 8, "Mecánica clásica: cinemática y dinámica.", 5, "Física I", "1° Semestre" },
                    { 6, "Ciencias Básicas", "FIS102", 8, "Electromagnetismo, óptica y termodinámica.", 5, "Física II", "2° Semestre" },
                    { 7, "Ciencias Básicas", "QUI101", 6, "Estructura atómica, enlaces y reacciones químicas.", 4, "Química General", "1° Semestre" },
                    { 8, "Ingeniería", "INF101", 8, "Lógica de programación, algoritmos y pseudocódigo.", 5, "Fundamentos de Programación", "1° Semestre" },
                    { 9, "Ingeniería", "INF102", 8, "Clases, herencia, polimorfismo y encapsulamiento.", 5, "Programación Orientada a Objetos", "2° Semestre" },
                    { 10, "Ingeniería", "INF103", 7, "Listas, pilas, colas, árboles y grafos.", 4, "Estructura de Datos", "3° Semestre" },
                    { 11, "Humanidades", "ADM101", 5, "Fundamentos de administración de organizaciones.", 3, "Administración y Gestión", "2° Semestre" },
                    { 12, "Humanidades", "COM101", 5, "Habilidades de expresión oral, escrita y lectura crítica.", 3, "Comunicación Oral y Escrita", "1° Semestre" },
                    { 13, "Idiomas", "ING101", 4, "Inglés básico: gramática, vocabulario y conversación.", 3, "Inglés I", "1° Semestre" },
                    { 14, "Idiomas", "ING102", 4, "Inglés intermedio aplicado a ciencias y tecnología.", 3, "Inglés II", "2° Semestre" },
                    { 15, "Humanidades", "ETI101", 4, "Valores, deontología y ética en el ejercicio profesional.", 3, "Ética Profesional", "4° Semestre" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Materias");
        }
    }
}
