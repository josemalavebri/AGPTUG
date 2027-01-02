using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class DescripcionesLineasInvestigacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Diseño, implementación y mejora de software, sistemas de datos, redes y soluciones de seguridad informática.");

            migrationBuilder.UpdateData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Estudio y evaluación de métodos computacionales, con énfasis en inteligencia artificial y análisis de datos.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "LineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: null);
        }
    }
}
