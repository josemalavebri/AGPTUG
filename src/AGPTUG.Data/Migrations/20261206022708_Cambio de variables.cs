using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    public partial class Cambiodevariables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Los cambios de esta migración ya fueron aplicados
            // directamente en SQL Server.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Orden",
                table: "CiclosAcademicos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CiclosAcademicos_Orden",
                table: "CiclosAcademicos",
                column: "Orden",
                unique: true);
        }
    }
}