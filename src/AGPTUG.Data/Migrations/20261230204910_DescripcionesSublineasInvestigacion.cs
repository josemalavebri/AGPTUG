using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class DescripcionesSublineasInvestigacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Diseño, construcción y mantenimiento de aplicaciones informáticas para resolver necesidades mediante procesos y herramientas de desarrollo.");

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Estudio y aplicación de técnicas para aprender de datos, reconocer patrones y apoyar la toma de decisiones.");

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Diseño, almacenamiento, consulta y administración de datos para asegurar su integridad, disponibilidad y uso eficiente.");

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 4,
                column: "Descripcion",
                value: "Diseño y evaluación de redes, protocolos y servicios para intercambiar información de forma segura y confiable.");

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Métodos y prácticas para especificar, desarrollar, probar y mantener software de calidad.");

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 6,
                column: "Descripcion",
                value: "Protección de sistemas, redes y datos mediante análisis de riesgos, controles de acceso y prevención de vulnerabilidades.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 4,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: null);

            migrationBuilder.UpdateData(
                table: "SublineasInvestigacion",
                keyColumn: "Id",
                keyValue: 6,
                column: "Descripcion",
                value: null);
        }
    }
}
