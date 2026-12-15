using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.PropuestasHistoricas.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Propuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Carrera = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: true),
                    CodigoInventario = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FechaIngresoBiblioteca = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ejemplares = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Autores = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tutor = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AnioPublicacion = table.Column<int>(type: "int", nullable: true),
                    Cd = table.Column<bool>(type: "bit", nullable: true),
                    EstadoRepositorio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    Estudiantes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propuestas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Propuestas");
        }
    }
}
