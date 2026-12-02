using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class CambioFase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Revisiones_Estado",
                table: "Revisiones");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Revisiones");

            migrationBuilder.AddColumn<int>(
                name: "EstadoRevisionId",
                table: "Revisiones",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "EstadosRevisiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosRevisiones", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EstadosRevisiones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "En proceso" },
                    { 3, "Con observaciones" },
                    { 4, "Aprobada" },
                    { 5, "Rechazada" }
                });

            migrationBuilder.InsertData(
                table: "Lineas",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Desarrollo" },
                    { 2, "Investigación" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "Apellidos", "Cedula", "ContrasenaHash", "Correo", "FechaCreacion", "LineaId", "Nombres", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "Mendoza Vera", "0901234567", "AQAAAAIAAYagAAAAEIar9NM2Slog3UcfM1PqQk4J8oKADYi0sztIeq4sIXSCa9r/8mHXHAJLb9m6cmlGPA==", "carlos.mendoza@example.com", new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Carlos Alberto", "0991234567" },
                    { 2, true, "Torres Ruiz", "0912345678", "AQAAAAIAAYagAAAAEO0XAUvsiVhzc8ru8wSbQ1QHRhex9wHvwToLYlk4emO+uADjpdaXOgd7wl3POMOhlA==", "maria.torres@example.com", new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Utc), 1, "María Fernanda", "0982345678" },
                    { 3, true, "Castro López", "0923456789", "AQAAAAIAAYagAAAAEK36ETluH2mk2ZUfMtZu1LFrcea8HnjelzXQZgm2SkdmO1TxRvJPd1XEtcopLv4hvA==", "andres.castro@example.com", new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Andrés Felipe", "0973456789" }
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

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_EstadoRevisionId",
                table: "Revisiones",
                column: "EstadoRevisionId");

            migrationBuilder.CreateIndex(
                name: "IX_EstadosRevisiones_Nombre",
                table: "EstadosRevisiones",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Revisiones_EstadosRevisiones_EstadoRevisionId",
                table: "Revisiones",
                column: "EstadoRevisionId",
                principalTable: "EstadosRevisiones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Revisiones_EstadosRevisiones_EstadoRevisionId",
                table: "Revisiones");

            migrationBuilder.DropTable(
                name: "EstadosRevisiones");

            migrationBuilder.DropIndex(
                name: "IX_Revisiones_EstadoRevisionId",
                table: "Revisiones");

            migrationBuilder.DeleteData(
                table: "Lineas",
                keyColumn: "Id",
                keyValue: 2);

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

            migrationBuilder.DeleteData(
                table: "Lineas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "EstadoRevisionId",
                table: "Revisiones");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Revisiones",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Pendiente");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Revisiones_Estado",
                table: "Revisiones",
                sql: "[Estado] IN ('Pendiente', 'En proceso', 'Con observaciones', 'Aprobada', 'Rechazada')");
        }
    }
}
