using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class NombreMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsuariosRoles",
                keyColumns: new[] { "RolId", "UsuarioId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "UsuariosRoles",
                keyColumns: new[] { "RolId", "UsuarioId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "UsuariosRoles",
                keyColumns: new[] { "RolId", "UsuarioId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaAsignacion",
                table: "UsuariosRoles",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "UsuariosRoles",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "LineaId",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Estudiantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cedula = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiantes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lineas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lineas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Propuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Estudiante1Id = table.Column<int>(type: "int", nullable: false),
                    Estudiante2Id = table.Column<int>(type: "int", nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ObjetivoGeneral = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ObjetivosEspecificos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alcance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propuestas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Propuestas_Estudiantes_Estudiante1Id",
                        column: x => x.Estudiante1Id,
                        principalTable: "Estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Propuestas_Estudiantes_Estudiante2Id",
                        column: x => x.Estudiante2Id,
                        principalTable: "Estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Asignaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropuestaId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asignaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Asignaciones_Propuestas_PropuestaId",
                        column: x => x.PropuestaId,
                        principalTable: "Propuestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Asignaciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Revisiones",
                columns: table => new
                {
                    AsignacionId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pendiente"),
                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Revisiones", x => x.AsignacionId);
                    table.CheckConstraint("CK_Revisiones_Estado", "[Estado] IN ('Pendiente', 'En proceso', 'Con observaciones', 'Aprobada', 'Rechazada')");
                    table.ForeignKey(
                        name: "FK_Revisiones_Asignaciones_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "Asignaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FasesRevisiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RevisionId = table.Column<int>(type: "int", nullable: false),
                    FaseId = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FasesRevisiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FasesRevisiones_Fases_FaseId",
                        column: x => x.FaseId,
                        principalTable: "Fases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FasesRevisiones_Revisiones_RevisionId",
                        column: x => x.RevisionId,
                        principalTable: "Revisiones",
                        principalColumn: "AsignacionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Fases",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Título" },
                    { 2, "Objetivo general" },
                    { 3, "Objetivos específicos" },
                    { 4, "Alcance" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_LineaId",
                table: "Usuarios",
                column: "LineaId");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_PropuestaId",
                table: "Asignaciones",
                column: "PropuestaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_UsuarioId",
                table: "Asignaciones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_FasesRevisiones_FaseId",
                table: "FasesRevisiones",
                column: "FaseId");

            migrationBuilder.CreateIndex(
                name: "IX_FasesRevisiones_RevisionId_FaseId",
                table: "FasesRevisiones",
                columns: new[] { "RevisionId", "FaseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Propuestas_Estudiante1Id",
                table: "Propuestas",
                column: "Estudiante1Id");

            migrationBuilder.CreateIndex(
                name: "IX_Propuestas_Estudiante2Id",
                table: "Propuestas",
                column: "Estudiante2Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Lineas_LineaId",
                table: "Usuarios",
                column: "LineaId",
                principalTable: "Lineas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Lineas_LineaId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "FasesRevisiones");

            migrationBuilder.DropTable(
                name: "Lineas");

            migrationBuilder.DropTable(
                name: "Fases");

            migrationBuilder.DropTable(
                name: "Revisiones");

            migrationBuilder.DropTable(
                name: "Asignaciones");

            migrationBuilder.DropTable(
                name: "Propuestas");

            migrationBuilder.DropTable(
                name: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_LineaId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "LineaId",
                table: "Usuarios");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaAsignacion",
                table: "UsuariosRoles",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "UsuariosRoles",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "Apellidos", "Cedula", "ContrasenaHash", "Correo", "FechaCreacion", "Nombres", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "Mendoza Vera", "0901234567", "AQAAAAIAAYagAAAAEIar9NM2Slog3UcfM1PqQk4J8oKADYi0sztIeq4sIXSCa9r/8mHXHAJLb9m6cmlGPA==", "carlos.mendoza@example.com", new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Carlos Alberto", "0991234567" },
                    { 2, true, "Torres Ruiz", "0912345678", "HAQAAAAIAAYagAAAAENzyv2KXfnz+tWJhYliovFSwOsYQEnkoGz841V5O/sNyTCt2yjWrEMRjttoK92fr7Q==", "maria.torres@example.com", new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), "María Fernanda", "0982345678" },
                    { 3, true, "Castro López", "0923456789", "AQAAAAIAAYagAAAAEK36ETluH2mk2ZUfMtZu1LFrcea8HnjelzXQZgm2SkdmO1TxRvJPd1XEtcopLv4hvA==", "andres.castro@example.com", new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Andrés Felipe", "0973456789" }
                });

            migrationBuilder.InsertData(
                table: "UsuariosRoles",
                columns: new[] { "RolId", "UsuarioId", "Activo", "FechaAsignacion" },
                values: new object[,]
                {
                    { 3, 1, true, new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 1, 2, true, new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 3, true, new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc) }
                });
        }
    }
}
