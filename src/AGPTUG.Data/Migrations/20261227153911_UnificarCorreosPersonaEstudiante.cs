using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class UnificarCorreosPersonaEstudiante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorreoEstudiantil",
                table: "Personas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PersonaId",
                table: "Estudiantes",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM Estudiantes GROUP BY Correo HAVING COUNT(*) > 1
                ) THROW 51000, 'Hay correos estudiantiles duplicados; resuélvalos antes de migrar.', 1;

                IF EXISTS (
                    SELECT 1 FROM Estudiantes AS e
                    INNER JOIN Personas AS p ON p.CorreoPersonal = e.Correo AND p.Cedula <> e.Cedula
                ) THROW 51001, 'Un correo de estudiante pertenece a otra persona; resuélvalo antes de migrar.', 1;

                IF EXISTS (
                    SELECT 1 FROM Estudiantes AS e INNER JOIN Personas AS p ON p.Cedula = e.Cedula
                    WHERE e.Activo = 1 AND p.Activo = 0
                ) THROW 51002, 'Un estudiante activo coincide con una persona inactiva; resuélvalo antes de migrar.', 1;

                UPDATE p SET CorreoEstudiantil = e.Correo
                FROM Personas AS p INNER JOIN Estudiantes AS e ON e.Cedula = p.Cedula;

                INSERT INTO Personas (Cedula, Nombres, Apellidos, CorreoPersonal,
                                      CorreoEstudiantil, Telefono, CarreraId, Activo)
                SELECT e.Cedula, e.Nombres, e.Apellidos, e.Correo, e.Correo,
                       e.Telefono, e.CarreraId, e.Activo
                FROM Estudiantes AS e
                WHERE NOT EXISTS (SELECT 1 FROM Personas AS p WHERE p.Cedula = e.Cedula);

                UPDATE e SET PersonaId = p.Id
                FROM Estudiantes AS e INNER JOIN Personas AS p ON p.Cedula = e.Cedula;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "PersonaId", table: "Estudiantes", type: "int", nullable: false,
                oldClrType: typeof(int), oldType: "int", oldNullable: true);

            migrationBuilder.DropColumn(name: "Correo", table: "Estudiantes");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CorreoEstudiantil",
                table: "Personas",
                column: "CorreoEstudiantil",
                unique: true,
                filter: "[CorreoEstudiantil] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_PersonaId",
                table: "Estudiantes",
                column: "PersonaId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiantes_Personas_PersonaId",
                table: "Estudiantes",
                column: "PersonaId",
                principalTable: "Personas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiantes_Personas_PersonaId",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Personas_CorreoEstudiantil",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_PersonaId",
                table: "Estudiantes");

            migrationBuilder.AddColumn<string>(
                name: "Correo",
                table: "Estudiantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE e SET Correo = COALESCE(p.CorreoEstudiantil, p.CorreoPersonal)
                FROM Estudiantes AS e INNER JOIN Personas AS p ON p.Id = e.PersonaId;
                """);

            migrationBuilder.DropColumn(name: "PersonaId", table: "Estudiantes");
            migrationBuilder.DropColumn(name: "CorreoEstudiantil", table: "Personas");
        }
    }
}
