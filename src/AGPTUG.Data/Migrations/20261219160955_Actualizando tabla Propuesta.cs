using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class ActualizandotablaPropuesta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoId",
                table: "Propuestas");

            migrationBuilder.RenameColumn(
                name: "PilotoId",
                table: "Propuestas",
                newName: "PilotoAntecedenteId");

            migrationBuilder.RenameIndex(
                name: "IX_Propuestas_PilotoId",
                table: "Propuestas",
                newName: "IX_Propuestas_PilotoAntecedenteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoAntecedenteId",
                table: "Propuestas",
                column: "PilotoAntecedenteId",
                principalTable: "Pilotos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoAntecedenteId",
                table: "Propuestas");

            migrationBuilder.RenameColumn(
                name: "PilotoAntecedenteId",
                table: "Propuestas",
                newName: "PilotoId");

            migrationBuilder.RenameIndex(
                name: "IX_Propuestas_PilotoAntecedenteId",
                table: "Propuestas",
                newName: "IX_Propuestas_PilotoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoId",
                table: "Propuestas",
                column: "PilotoId",
                principalTable: "Pilotos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
