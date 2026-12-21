using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class Integrandotitulos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TituloAcademico",
                table: "PerfilesDocentes",
                newName: "TituloTercerNivel");

            migrationBuilder.RenameColumn(
                name: "Especialidad",
                table: "PerfilesDocentes",
                newName: "TituloCuartoNivel");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TituloTercerNivel",
                table: "PerfilesDocentes",
                newName: "TituloAcademico");

            migrationBuilder.RenameColumn(
                name: "TituloCuartoNivel",
                table: "PerfilesDocentes",
                newName: "Especialidad");
        }
    }
}
