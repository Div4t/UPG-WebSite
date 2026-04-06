using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UPG.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarContrasenasAlumnos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "b79438f1513e08c676d10a36eb8a6684fcc6bf910443da868f5fa816d6dda56b");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 6,
                column: "Password",
                value: "b4805777192dc9396590b9fe0998eb06f8cd27519d3ad715e08cc21de4918e2f");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 7,
                column: "Password",
                value: "379c8039ba4f94f12dc85409da4693f125d542560ab63a0c1e752d81dae0f5e1");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 8,
                column: "Password",
                value: "30aa739086640549bab4127f37ee6c0eee414f3891e217b1122dc818aedd1940");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 9,
                column: "Password",
                value: "fdef3c34eb6cb59aea538860cb99de05a244e9b89ec30590b92ad685de8be99a");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 10,
                column: "Password",
                value: "f33245cc058ec7c734db30da920e149436bf07052e68c9df87c85878696eeffa");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 11,
                column: "Password",
                value: "486f5b465e7cc640ffe96a97587823ed2e6c5b7ba5858f591488f0508bbb1155");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 12,
                column: "Password",
                value: "332a43ce6a7c784a53c21fa5f74be61959af9310aafabc13c92eb989716b2b49");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 13,
                column: "Password",
                value: "9c639aed67c4da2cec8f84dc9f350df23ec047ac34af1709dd0334ddd57c80bb");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 14,
                column: "Password",
                value: "a3b4b818cfb2a85fcf5f80046ee45e312e3da010fe921cdfdaa70e8fcb5331d6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 6,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 7,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 8,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 9,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 10,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 11,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 12,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 13,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 14,
                column: "Password",
                value: "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0");
        }
    }
}
