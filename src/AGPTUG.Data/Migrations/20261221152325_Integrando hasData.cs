using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class IntegrandohasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "LineasInvestigacion",
                columns: new[] { "Id", "Activo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, null, "Desarrollo" },
                    { 2, true, null, "Investigación" }
                });

            migrationBuilder.InsertData(
                table: "SublineasInvestigacion",
                columns: new[] { "Id", "Activo", "Descripcion", "LineaInvestigacionId", "Nombre" },
                values: new object[,]
                {
                    { 1, true, null, 1, "Desarrollo de Software" },
                    { 2, true, null, 2, "Inteligencia Artificial" },
                    { 3, true, null, 1, "Bases de Datos" },
                    { 4, true, null, 1, "Redes y Telecomunicaciones" },
                    { 5, true, null, 1, "Ingeniería de Software" },
                    { 6, true, null, 1, "Seguridad Informática" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
