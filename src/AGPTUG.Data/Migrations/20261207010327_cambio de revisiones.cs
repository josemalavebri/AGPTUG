using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    public partial class cambioderevisiones : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Revisiones_VersionPropuestaId",
                table: "Revisiones");

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_VersionPropuestaId",
                table: "Revisiones",
                column: "VersionPropuestaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Revisiones_VersionPropuestaId",
                table: "Revisiones");

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_VersionPropuestaId",
                table: "Revisiones",
                column: "VersionPropuestaId",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CiclosAcademicos_Orden",
                table: "CiclosAcademicos",
                sql: "[Orden] > 0");
        }
    }
}