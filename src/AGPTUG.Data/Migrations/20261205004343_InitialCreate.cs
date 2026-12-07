using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosAsignaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosAsignaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCiclo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCiclo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosRevisiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EsFinal = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosRevisiones", x => x.Id);
                });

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
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiantes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LineasInvestigacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineasInvestigacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTrabajosTitulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTrabajosTitulacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CiclosAcademicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    EstadoCicloId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CiclosAcademicos", x => x.Id);
                    table.CheckConstraint("CK_CiclosAcademicos_Fechas", "[FechaFin] > [FechaInicio]");
                    table.CheckConstraint("CK_CiclosAcademicos_Orden", "[Orden] > 0");
                    table.ForeignKey(
                        name: "FK_CiclosAcademicos_EstadosCiclo_EstadoCicloId",
                        column: x => x.EstadoCicloId,
                        principalTable: "EstadosCiclo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SublineasInvestigacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LineaInvestigacionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SublineasInvestigacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SublineasInvestigacion_LineasInvestigacion_LineaInvestigacionId",
                        column: x => x.LineaInvestigacionId,
                        principalTable: "LineasInvestigacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cedula = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorreoPersonal = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    TipoTrabajoTitulacionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Personas_TiposTrabajosTitulacion_TipoTrabajoTitulacionId",
                        column: x => x.TipoTrabajoTitulacionId,
                        principalTable: "TiposTrabajosTitulacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<int>(type: "int", nullable: false),
                    ContrasenaHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UltimoAcceso = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosRoles",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaDesactivacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosRoles", x => new { x.UsuarioId, x.RolId });
                    table.CheckConstraint("CK_UsuariosRoles_Fechas", "[FechaDesactivacion] IS NULL OR [FechaDesactivacion] >= [FechaAsignacion]");
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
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
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    EstadoAsignacionId = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    FechaFinalizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asignaciones", x => x.Id);
                    table.CheckConstraint("CK_Asignaciones_Fechas", "[FechaFinalizacion] IS NULL OR [FechaFinalizacion] >= [FechaAsignacion]");
                    table.ForeignKey(
                        name: "FK_Asignaciones_EstadosAsignaciones_EstadoAsignacionId",
                        column: x => x.EstadoAsignacionId,
                        principalTable: "EstadosAsignaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Asignaciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Observaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RevisionId = table.Column<int>(type: "int", nullable: false),
                    Contenido = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    FechaObservacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Observaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParticipacionesPropuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropuestaId = table.Column<int>(type: "int", nullable: false),
                    EstudianteId = table.Column<int>(type: "int", nullable: false),
                    CicloAcademicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParticipacionesPropuestas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParticipacionesPropuestas_CiclosAcademicos_CicloAcademicoId",
                        column: x => x.CicloAcademicoId,
                        principalTable: "CiclosAcademicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParticipacionesPropuestas_Estudiantes_EstudianteId",
                        column: x => x.EstudianteId,
                        principalTable: "Estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pilotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersionPropuestaId = table.Column<int>(type: "int", nullable: false),
                    CicloInicioId = table.Column<int>(type: "int", nullable: false),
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
                });

            migrationBuilder.CreateTable(
                name: "Propuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CicloAcademicoId = table.Column<int>(type: "int", nullable: false),
                    PilotoId = table.Column<int>(type: "int", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propuestas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Propuestas_CiclosAcademicos_CicloAcademicoId",
                        column: x => x.CicloAcademicoId,
                        principalTable: "CiclosAcademicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Propuestas_Pilotos_PilotoId",
                        column: x => x.PilotoId,
                        principalTable: "Pilotos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VersionesPropuestas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropuestaId = table.Column<int>(type: "int", nullable: false),
                    NumeroVersion = table.Column<int>(type: "int", nullable: false),
                    VersionAnteriorId = table.Column<int>(type: "int", nullable: true),
                    SublineaInvestigacionId = table.Column<int>(type: "int", nullable: false),
                    DocenteAuspicia = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TieneDocenteAuspiciante = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EsProyectoFci = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    NombreFci = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ObjetivoGeneral = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ObjetivosEspecificos = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Alcance = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    EsActual = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionesPropuestas", x => x.Id);
                    table.CheckConstraint("CK_VersionesPropuestas_VersionAnterior", "([NumeroVersion] = 1 AND [VersionAnteriorId] IS NULL) OR ([NumeroVersion] = 2 AND [VersionAnteriorId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_VersionesPropuestas_Propuestas_PropuestaId",
                        column: x => x.PropuestaId,
                        principalTable: "Propuestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VersionesPropuestas_SublineasInvestigacion_SublineaInvestigacionId",
                        column: x => x.SublineaInvestigacionId,
                        principalTable: "SublineasInvestigacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VersionesPropuestas_VersionesPropuestas_VersionAnteriorId",
                        column: x => x.VersionAnteriorId,
                        principalTable: "VersionesPropuestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Revisiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersionPropuestaId = table.Column<int>(type: "int", nullable: false),
                    AsignacionId = table.Column<int>(type: "int", nullable: false),
                    EstadoRevisionId = table.Column<int>(type: "int", nullable: false),
                    FechaRevision = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Revisiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Revisiones_Asignaciones_AsignacionId",
                        column: x => x.AsignacionId,
                        principalTable: "Asignaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Revisiones_EstadosRevisiones_EstadoRevisionId",
                        column: x => x.EstadoRevisionId,
                        principalTable: "EstadosRevisiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Revisiones_VersionesPropuestas_VersionPropuestaId",
                        column: x => x.VersionPropuestaId,
                        principalTable: "VersionesPropuestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "EstadosAsignaciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "Asignado" },
                    { 3, "Pendiente-Cambio-Asignacion" }
                });

            migrationBuilder.InsertData(
                table: "EstadosCiclo",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Vigente" },
                    { 2, "Cerrado" },
                    { 3, "Planificado" }
                });

            migrationBuilder.InsertData(
                table: "EstadosRevisiones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "En proceso" },
                    { 3, "Cambio" },
                    { 4, "Pendiente-Estudiante" }
                });

            migrationBuilder.InsertData(
                table: "EstadosRevisiones",
                columns: new[] { "Id", "EsFinal", "Nombre" },
                values: new object[,]
                {
                    { 5, true, "Aprobado" },
                    { 6, true, "Rechazado" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Activo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Revisor" },
                    { 2, true, "Coordinador" },
                    { 3, true, "Administrador" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_EstadoAsignacionId",
                table: "Asignaciones",
                column: "EstadoAsignacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_PropuestaId",
                table: "Asignaciones",
                column: "PropuestaId");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_UsuarioId",
                table: "Asignaciones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_CiclosAcademicos_EstadoCicloId",
                table: "CiclosAcademicos",
                column: "EstadoCicloId",
                unique: true,
                filter: "[EstadoCicloId] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_CiclosAcademicos_Nombre",
                table: "CiclosAcademicos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CiclosAcademicos_Orden",
                table: "CiclosAcademicos",
                column: "Orden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstadosAsignaciones_Nombre",
                table: "EstadosAsignaciones",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstadosCiclo_Nombre",
                table: "EstadosCiclo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstadosRevisiones_Nombre",
                table: "EstadosRevisiones",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Cedula",
                table: "Estudiantes",
                column: "Cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LineasInvestigacion_Nombre",
                table: "LineasInvestigacion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Observaciones_RevisionId",
                table: "Observaciones",
                column: "RevisionId");

            migrationBuilder.CreateIndex(
                name: "IX_ParticipacionesPropuestas_CicloAcademicoId",
                table: "ParticipacionesPropuestas",
                column: "CicloAcademicoId");

            migrationBuilder.CreateIndex(
                name: "IX_ParticipacionesPropuestas_EstudianteId_CicloAcademicoId",
                table: "ParticipacionesPropuestas",
                columns: new[] { "EstudianteId", "CicloAcademicoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ParticipacionesPropuestas_PropuestaId_EstudianteId_CicloAcademicoId",
                table: "ParticipacionesPropuestas",
                columns: new[] { "PropuestaId", "EstudianteId", "CicloAcademicoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Cedula",
                table: "Personas",
                column: "Cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_CorreoPersonal",
                table: "Personas",
                column: "CorreoPersonal",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoTrabajoTitulacionId",
                table: "Personas",
                column: "TipoTrabajoTitulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Pilotos_CicloInicioId",
                table: "Pilotos",
                column: "CicloInicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pilotos_VersionPropuestaId",
                table: "Pilotos",
                column: "VersionPropuestaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Propuestas_CicloAcademicoId",
                table: "Propuestas",
                column: "CicloAcademicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Propuestas_PilotoId",
                table: "Propuestas",
                column: "PilotoId");

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_AsignacionId",
                table: "Revisiones",
                column: "AsignacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_EstadoRevisionId",
                table: "Revisiones",
                column: "EstadoRevisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_VersionPropuestaId",
                table: "Revisiones",
                column: "VersionPropuestaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Nombre",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SublineasInvestigacion_LineaInvestigacionId_Nombre",
                table: "SublineasInvestigacion",
                columns: new[] { "LineaInvestigacionId", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposTrabajosTitulacion_Nombre",
                table: "TiposTrabajosTitulacion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PersonaId",
                table: "Usuarios",
                column: "PersonaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosRoles_RolId",
                table: "UsuariosRoles",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionesPropuestas_PropuestaId",
                table: "VersionesPropuestas",
                column: "PropuestaId",
                unique: true,
                filter: "[EsActual] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_VersionesPropuestas_PropuestaId_NumeroVersion",
                table: "VersionesPropuestas",
                columns: new[] { "PropuestaId", "NumeroVersion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VersionesPropuestas_SublineaInvestigacionId",
                table: "VersionesPropuestas",
                column: "SublineaInvestigacionId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionesPropuestas_VersionAnteriorId",
                table: "VersionesPropuestas",
                column: "VersionAnteriorId",
                unique: true,
                filter: "[VersionAnteriorId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Asignaciones_Propuestas_PropuestaId",
                table: "Asignaciones",
                column: "PropuestaId",
                principalTable: "Propuestas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Observaciones_Revisiones_RevisionId",
                table: "Observaciones",
                column: "RevisionId",
                principalTable: "Revisiones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParticipacionesPropuestas_Propuestas_PropuestaId",
                table: "ParticipacionesPropuestas",
                column: "PropuestaId",
                principalTable: "Propuestas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pilotos_VersionesPropuestas_VersionPropuestaId",
                table: "Pilotos",
                column: "VersionPropuestaId",
                principalTable: "VersionesPropuestas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VersionesPropuestas_Propuestas_PropuestaId",
                table: "VersionesPropuestas");

            migrationBuilder.DropTable(
                name: "Observaciones");

            migrationBuilder.DropTable(
                name: "ParticipacionesPropuestas");

            migrationBuilder.DropTable(
                name: "UsuariosRoles");

            migrationBuilder.DropTable(
                name: "Revisiones");

            migrationBuilder.DropTable(
                name: "Estudiantes");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Asignaciones");

            migrationBuilder.DropTable(
                name: "EstadosRevisiones");

            migrationBuilder.DropTable(
                name: "EstadosAsignaciones");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Personas");

            migrationBuilder.DropTable(
                name: "TiposTrabajosTitulacion");

            migrationBuilder.DropTable(
                name: "Propuestas");

            migrationBuilder.DropTable(
                name: "Pilotos");

            migrationBuilder.DropTable(
                name: "CiclosAcademicos");

            migrationBuilder.DropTable(
                name: "VersionesPropuestas");

            migrationBuilder.DropTable(
                name: "EstadosCiclo");

            migrationBuilder.DropTable(
                name: "SublineasInvestigacion");

            migrationBuilder.DropTable(
                name: "LineasInvestigacion");
        }
    }
}
