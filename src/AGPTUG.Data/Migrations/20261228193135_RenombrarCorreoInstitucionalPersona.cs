using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarCorreoInstitucionalPersona : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personas_CorreoEstudiantil",
                table: "Personas");

            migrationBuilder.RenameColumn(
                name: "CorreoEstudiantil",
                table: "Personas",
                newName: "CorreoInstitucional");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CorreoInstitucional",
                table: "Personas",
                column: "CorreoInstitucional",
                unique: true,
                filter: "[CorreoInstitucional] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personas_CorreoInstitucional",
                table: "Personas");

            migrationBuilder.RenameColumn(
                name: "CorreoInstitucional",
                table: "Personas",
                newName: "CorreoEstudiantil");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CorreoEstudiantil",
                table: "Personas",
                column: "CorreoEstudiantil",
                unique: true,
                filter: "[CorreoEstudiantil] IS NOT NULL");
        }
    }
}
