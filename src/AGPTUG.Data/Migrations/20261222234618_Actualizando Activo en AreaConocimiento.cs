using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class ActualizandoActivoenAreaConocimiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Agregar columna temporalmente nullable.
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "AreasConocimiento",
                type: "bit",
                nullable: true);

            // Inicializar registros existentes.
            migrationBuilder.Sql(
                """
                UPDATE AreasConocimiento
                SET Activo = 1
                WHERE Activo IS NULL;
                """);

            // Convertir la columna en obligatoria.
            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "AreasConocimiento",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "AreasConocimiento");
        }
    }
}