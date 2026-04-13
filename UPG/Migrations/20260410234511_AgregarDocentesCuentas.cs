using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDocentesCuentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Email", "Nombre", "Password", "Rol" },
                values: new object[,]
                {
                    { 15, "roberto.sanchez@upg.edu.mx",   "Dr. Roberto Sánchez",       "8b1749c521a76559c5531b27fdfce197b26c24560e57bb41c7d02bb52cb4f5f0", "Docente" },
                    { 16, "laura.vega@upg.edu.mx",        "Ing. Laura Vega",            "467667adcc1c49c56c81b22e074ff229097181724c44092f323461f698f108e6",  "Docente" },
                    { 17, "ana.torres@upg.edu.mx",        "Mtra. Ana Torres",           "b79438f1513e08c676d10a36eb8a6684fcc6bf910443da868f5fa816d6dda56b",  "Docente" },
                    { 18, "miguel.rios@upg.edu.mx",       "Dr. Miguel Ríos",            "332a43ce6a7c784a53c21fa5f74be61959af9310aafabc13c92eb989716b2b49",  "Docente" },
                    { 19, "patricia.luna@upg.edu.mx",     "Mtra. Patricia Luna",        "d96095aeab74305cc768dc2e6151a116de1e377ed1cdf59d576d018ffd68e42a",  "Docente" },
                    { 20, "jorge.morales@upg.edu.mx",     "Lic. Jorge Morales",         "fec749271dc8d0d064133b7cdd55a730a103427c17231b7b19989bf6ba55d5b3",  "Docente" },
                    { 21, "carmen.flores@upg.edu.mx",     "Dra. Carmen Flores",         "665bb3e7ba39d306a51b20cfa2272b147e7b3d96774c585e0a34a74d1cf34528",  "Docente" },
                    { 22, "pedro.jimenez@upg.edu.mx",     "Dr. Pedro Jiménez",          "bbd6d28393de6d242035a64bafb860932ecd5be365efe5fa6c032ce966128ec1",  "Docente" },
                    { 23, "rosa.mendoza@upg.edu.mx",      "Mtra. Rosa Mendoza",         "030eca288c02d9c53055325310a0be1462fc73db3f8fdd25480721dce8d76c3a",  "Docente" },
                    { 24, "francisco.guerrero@upg.edu.mx","Ing. Francisco Guerrero",    "7be9ceef16a521c6a0e4382603fa2a0a4eecf6aa3b70e73d7d4291b3a2c79e60",  "Docente" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValues: new object[] { 15, 16, 17, 18, 19, 20, 21, 22, 23, 24 });
        }
    }
}
