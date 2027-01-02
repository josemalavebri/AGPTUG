using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class RequerirDescripcionLineaInvestigacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [LineasInvestigacion]
                SET [Descripcion] = N'Descripción pendiente de completar.'
                WHERE [Descripcion] IS NULL
                    OR LEN(REPLACE(REPLACE(REPLACE([Descripcion], NCHAR(9), N''), NCHAR(10), N''), NCHAR(13), N'')) = 0;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "LineasInvestigacion",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "LineasInvestigacion",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
