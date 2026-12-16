
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class IntegrandoCarreras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Personas",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CarreraId",
                table: "Personas",
                type: "int",
                nullable: true);

            // CarreraId se agrega temporalmente como nullable.
            migrationBuilder.AddColumn<int>(
                name: "CarreraId",
                table: "Estudiantes",
                type: "int",
                nullable: true);

            // TipoTrabajoTitulacionId también se agrega temporalmente como nullable.
            migrationBuilder.AddColumn<int>(
                name: "TipoTrabajoTitulacionId",
                table: "Estudiantes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Carreras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false),
                    Activo = table.Column<bool>(
                        type: "bit",
                        nullable: false,
                        defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carreras", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Carreras",
                columns: new[] { "Id", "Activo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Sistemas" },
                    { 2, true, "Software" }
                });

            // Inicialización de datos históricos.
            // Ajustar estos identificadores según los datos reales.
            migrationBuilder.Sql("""
                UPDATE Estudiantes
                SET CarreraId = 1
                WHERE CarreraId IS NULL;

                UPDATE Estudiantes
                SET TipoTrabajoTitulacionId = 1
                WHERE TipoTrabajoTitulacionId IS NULL;
                """);

            // Convertir las columnas en obligatorias después de inicializarlas.
            migrationBuilder.AlterColumn<int>(
                name: "CarreraId",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TipoTrabajoTitulacionId",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CarreraId",
                table: "Personas",
                column: "CarreraId");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_CarreraId",
                table: "Estudiantes",
                column: "CarreraId");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Carreras_Nombre",
                table: "Carreras",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_Carreras_CarreraId",
                table: "Estudiantes",
                column: "CarreraId",
                principalTable: "Carreras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes",
                column: "TipoTrabajoTitulacionId",
                principalTable: "TiposTrabajosTitulacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Carreras_CarreraId",
                table: "Personas",
                column: "CarreraId",
                principalTable: "Carreras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_Carreras_CarreraId",
                table: "Estudiantes");

            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Carreras_CarreraId",
                table: "Personas");

            migrationBuilder.DropTable(
                name: "Carreras");

            migrationBuilder.DropIndex(
                name: "IX_Personas_CarreraId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_CarreraId",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "CarreraId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "CarreraId",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "TipoTrabajoTitulacionId",
                table: "Estudiantes");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Personas",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);
        }
    }
}
