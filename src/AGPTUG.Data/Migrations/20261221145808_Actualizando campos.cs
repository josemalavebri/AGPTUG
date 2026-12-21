using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class Actualizandocampos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
