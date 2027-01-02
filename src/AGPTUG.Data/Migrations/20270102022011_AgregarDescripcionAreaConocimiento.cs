using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDescripcionAreaConocimiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "AreasConocimiento",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Diseño y construcción de aplicaciones y sistemas de software.");

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Métodos y sistemas de aprendizaje automático, razonamiento y generación de contenido.");

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Modelado, almacenamiento, consulta y administración de datos.");

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 4,
                column: "Descripcion",
                value: "Comunicación de datos, conectividad e infraestructura de redes.");

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Procesos, arquitectura y calidad durante el ciclo de vida del software.");

            migrationBuilder.UpdateData(
                table: "AreasConocimiento",
                keyColumn: "Id",
                keyValue: 6,
                column: "Descripcion",
                value: "Protección de sistemas, redes y datos frente a amenazas.");

            migrationBuilder.Sql("""
                UPDATE [AreasConocimiento]
                SET [Descripcion] = [Nombre]
                WHERE [Descripcion] IS NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "AreasConocimiento",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "AreasConocimiento");
        }
    }
}
