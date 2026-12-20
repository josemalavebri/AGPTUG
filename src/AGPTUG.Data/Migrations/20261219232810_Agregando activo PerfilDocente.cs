using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoactivoPerfilDocente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "PerfilesDocentes",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "PerfilesDocentes");
        }
    }
}