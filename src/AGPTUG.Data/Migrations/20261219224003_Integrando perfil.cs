using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class Integrandoperfil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Personas");

            migrationBuilder.CreateTable(
                name: "AreasConocimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreasConocimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PerfilesDocentes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<int>(type: "int", nullable: false),
                    TipoTrabajoTitulacionId = table.Column<int>(type: "int", nullable: false),
                    TituloAcademico = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Especialidad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilesDocentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilesDocentes_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerfilesDocentes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                        column: x => x.TipoTrabajoTitulacionId,
                        principalTable: "TiposTrabajosTitulacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PerfilesDocentesAreasConocimiento",
                columns: table => new
                {
                    PerfilDocenteId = table.Column<int>(type: "int", nullable: false),
                    AreaConocimientoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilesDocentesAreasConocimiento", x => new { x.PerfilDocenteId, x.AreaConocimientoId });
                    table.ForeignKey(
                        name: "FK_PerfilesDocentesAreasConocimiento_AreasConocimiento_AreaConocimientoId",
                        column: x => x.AreaConocimientoId,
                        principalTable: "AreasConocimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerfilesDocentesAreasConocimiento_PerfilesDocentes_PerfilDocenteId",
                        column: x => x.PerfilDocenteId,
                        principalTable: "PerfilesDocentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AreasConocimiento",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Desarrollo de software" },
                    { 2, "Inteligencia artificial" },
                    { 3, "Bases de datos" },
                    { 4, "Redes y telecomunicaciones" },
                    { 5, "Ingeniería de software" },
                    { 6, "Seguridad informática" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AreasConocimiento_Nombre",
                table: "AreasConocimiento",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilesDocentes_PersonaId",
                table: "PerfilesDocentes",
                column: "PersonaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerfilesDocentes_TipoTrabajoTitulacionId",
                table: "PerfilesDocentes",
                column: "TipoTrabajoTitulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilesDocentesAreasConocimiento_AreaConocimientoId",
                table: "PerfilesDocentesAreasConocimiento",
                column: "AreaConocimientoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Personas",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "PerfilesDocentesAreasConocimiento");

            migrationBuilder.DropTable(
                name: "AreasConocimiento");

            migrationBuilder.DropTable(
                name: "PerfilesDocentes");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Personas",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
