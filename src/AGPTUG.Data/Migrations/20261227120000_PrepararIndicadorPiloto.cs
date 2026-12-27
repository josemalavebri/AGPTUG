using AGPTUG.Data.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations;

[DbContext(typeof(AGPTUGDbContext))]
[Migration("20261227120000_PrepararIndicadorPiloto")]
public partial class PrepararIndicadorPiloto : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "EsPiloto",
            table: "Propuestas",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.Sql("""
            UPDATE propuesta
            SET propuesta.EsPiloto = 1
            FROM [Propuestas] AS propuesta
            INNER JOIN [VersionesPropuestas] AS version
                ON version.PropuestaId = propuesta.Id
            INNER JOIN [Pilotos] AS piloto
                ON piloto.VersionPropuestaId = version.Id;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EsPiloto",
            table: "Propuestas");
    }
}
