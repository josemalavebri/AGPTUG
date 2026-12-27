using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class SustituirPilotosPorPropuestas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoAntecedenteId",
                table: "Propuestas");

            migrationBuilder.RenameColumn(
                name: "PilotoAntecedenteId",
                table: "Propuestas",
                newName: "PropuestaPilotoAntecedenteId");

            migrationBuilder.RenameIndex(
                name: "IX_Propuestas_PilotoAntecedenteId",
                table: "Propuestas",
                newName: "IX_Propuestas_PropuestaPilotoAntecedenteId");

            migrationBuilder.Sql("""
                UPDATE origen SET EsPiloto = 1
                FROM Propuestas AS origen
                INNER JOIN VersionesPropuestas AS version ON version.PropuestaId = origen.Id
                INNER JOIN Pilotos AS piloto ON piloto.VersionPropuestaId = version.Id;

                UPDATE derivada SET PropuestaPilotoAntecedenteId = version.PropuestaId
                FROM Propuestas AS derivada
                INNER JOIN Pilotos AS piloto ON piloto.Id = derivada.PropuestaPilotoAntecedenteId
                INNER JOIN VersionesPropuestas AS version ON version.Id = piloto.VersionPropuestaId;
                """);

            migrationBuilder.DropTable(name: "Pilotos");

            migrationBuilder.AddForeignKey(
                name: "FK_Propuestas_Propuestas_PropuestaPilotoAntecedenteId",
                table: "Propuestas",
                column: "PropuestaPilotoAntecedenteId",
                principalTable: "Propuestas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Propuestas_Propuestas_PropuestaPilotoAntecedenteId",
                table: "Propuestas");

            migrationBuilder.RenameColumn(
                name: "PropuestaPilotoAntecedenteId",
                table: "Propuestas",
                newName: "PilotoAntecedenteId");

            migrationBuilder.RenameIndex(
                name: "IX_Propuestas_PropuestaPilotoAntecedenteId",
                table: "Propuestas",
                newName: "IX_Propuestas_PilotoAntecedenteId");

            migrationBuilder.CreateTable(
                name: "Pilotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CicloInicioId = table.Column<int>(type: "int", nullable: false),
                    VersionPropuestaId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pilotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pilotos_CiclosAcademicos_CicloInicioId",
                        column: x => x.CicloInicioId,
                        principalTable: "CiclosAcademicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pilotos_VersionesPropuestas_VersionPropuestaId",
                        column: x => x.VersionPropuestaId,
                        principalTable: "VersionesPropuestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pilotos_CicloInicioId",
                table: "Pilotos",
                column: "CicloInicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pilotos_VersionPropuestaId",
                table: "Pilotos",
                column: "VersionPropuestaId",
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO Pilotos (CicloInicioId, VersionPropuestaId, Activo, FechaCreacion)
                SELECT propuesta.CicloAcademicoId, version.Id, propuesta.Activo, propuesta.FechaRegistro
                FROM Propuestas AS propuesta
                CROSS APPLY (
                    SELECT TOP (1) v.Id FROM VersionesPropuestas AS v
                    WHERE v.PropuestaId = propuesta.Id
                    ORDER BY v.NumeroVersion, v.Id
                ) AS version
                WHERE propuesta.EsPiloto = 1;

                UPDATE derivada SET PilotoAntecedenteId = piloto.Id
                FROM Propuestas AS derivada
                INNER JOIN Propuestas AS origen ON origen.Id = derivada.PilotoAntecedenteId
                INNER JOIN VersionesPropuestas AS version ON version.PropuestaId = origen.Id
                INNER JOIN Pilotos AS piloto ON piloto.VersionPropuestaId = version.Id;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Propuestas_Pilotos_PilotoAntecedenteId",
                table: "Propuestas",
                column: "PilotoAntecedenteId",
                principalTable: "Pilotos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
