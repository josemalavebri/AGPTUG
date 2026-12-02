using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class integrandoestados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Piloto",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EstadoAsignacionId",
                table: "Asignaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "EstadoAsignacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoAsignacion", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_EstadoAsignacionId",
                table: "Asignaciones",
                column: "EstadoAsignacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Asignaciones_EstadoAsignacion_EstadoAsignacionId",
                table: "Asignaciones",
                column: "EstadoAsignacionId",
                principalTable: "EstadoAsignacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Asignaciones_EstadoAsignacion_EstadoAsignacionId",
                table: "Asignaciones");

            migrationBuilder.DropTable(
                name: "EstadoAsignacion");

            migrationBuilder.DropIndex(
                name: "IX_Asignaciones_EstadoAsignacionId",
                table: "Asignaciones");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Propuestas");

            migrationBuilder.DropColumn(
                name: "Piloto",
                table: "Propuestas");

            migrationBuilder.DropColumn(
                name: "EstadoAsignacionId",
                table: "Asignaciones");
        }
    }
}
