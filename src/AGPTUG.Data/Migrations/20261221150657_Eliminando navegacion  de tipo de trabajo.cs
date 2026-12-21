using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class Eliminandonavegaciondetipodetrabajo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "TipoTrabajoTitulacionId",
                table: "Estudiantes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoTrabajoTitulacionId",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
