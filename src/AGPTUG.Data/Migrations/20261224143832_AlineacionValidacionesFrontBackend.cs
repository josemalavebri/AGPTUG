using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlineacionValidacionesFrontBackend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [Personas]
                SET [CarreraId] = 2
                WHERE [CarreraId] IS NULL;

                UPDATE [Personas]
                SET [Telefono] = '0000000000'
                WHERE [Telefono] IS NULL OR LEN([Telefono]) <> 10;

                UPDATE [Estudiantes]
                SET [Telefono] = '0000000000'
                WHERE [Telefono] IS NULL OR LEN([Telefono]) <> 10;
                """);

            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Personas] WHERE [CarreraId] IS NULL)
                    THROW 50001, 'Existen personas sin carrera. Asigne una carrera antes de aplicar esta migracion.', 1;
                IF EXISTS (SELECT 1 FROM [Personas] WHERE [Telefono] IS NULL OR LEN([Telefono]) > 10)
                    THROW 50002, 'Existen telefonos de personas nulos o con mas de 10 caracteres.', 1;
                IF EXISTS (SELECT 1 FROM [Estudiantes] WHERE [Telefono] IS NULL OR LEN([Telefono]) > 10)
                    THROW 50003, 'Existen telefonos de estudiantes nulos o con mas de 10 caracteres.', 1;
                IF EXISTS (SELECT 1 FROM [LineasInvestigacion] WHERE LEN([Descripcion]) > 500)
                    THROW 50004, 'Existen descripciones de lineas con mas de 500 caracteres.', 1;
                IF EXISTS (SELECT 1 FROM [SublineasInvestigacion] WHERE LEN([Descripcion]) > 500)
                    THROW 50005, 'Existen descripciones de sublineas con mas de 500 caracteres.', 1;
                IF EXISTS (SELECT 1 FROM [VersionesPropuestas]
                    WHERE [TieneDocenteAuspiciante] = 1 AND LEN(LTRIM(RTRIM([DocenteAuspicia]))) = 0)
                    THROW 50006, 'Existen versiones con auspiciante sin nombre.', 1;
                IF EXISTS (SELECT 1 FROM [VersionesPropuestas]
                    WHERE [EsProyectoFci] = 1 AND ([NombreFci] IS NULL OR LEN(LTRIM(RTRIM([NombreFci]))) = 0))
                    THROW 50007, 'Existen versiones FCI sin nombre.', 1;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "ObjetivosEspecificos",
                table: "VersionesPropuestas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<string>(
                name: "ObjetivoGeneral",
                table: "VersionesPropuestas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "Alcance",
                table: "VersionesPropuestas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "SublineasInvestigacion",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Personas",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<int>(
                name: "CarreraId",
                table: "Personas",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TituloCuartoNivel",
                table: "PerfilesDocentes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "LineasInvestigacion",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Estudiantes",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_VersionesPropuestas_DocenteAuspiciante",
                table: "VersionesPropuestas",
                sql: "[TieneDocenteAuspiciante] = 0 OR LEN(LTRIM(RTRIM([DocenteAuspicia]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_VersionesPropuestas_NombreFci",
                table: "VersionesPropuestas",
                sql: "[EsProyectoFci] = 0 OR ([NombreFci] IS NOT NULL AND LEN(LTRIM(RTRIM([NombreFci]))) > 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [VersionesPropuestas]
                    WHERE LEN([ObjetivoGeneral]) > 2000
                       OR LEN([ObjetivosEspecificos]) > 4000
                       OR LEN([Alcance]) > 4000)
                    THROW 50008, 'Hay textos de propuestas que superan los limites de la version anterior.', 1;
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_VersionesPropuestas_DocenteAuspiciante",
                table: "VersionesPropuestas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_VersionesPropuestas_NombreFci",
                table: "VersionesPropuestas");

            migrationBuilder.AlterColumn<string>(
                name: "ObjetivosEspecificos",
                table: "VersionesPropuestas",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ObjetivoGeneral",
                table: "VersionesPropuestas",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Alcance",
                table: "VersionesPropuestas",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "SublineasInvestigacion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Personas",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<int>(
                name: "CarreraId",
                table: "Personas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TituloCuartoNivel",
                table: "PerfilesDocentes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "LineasInvestigacion",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Estudiantes",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);
        }
    }
}
