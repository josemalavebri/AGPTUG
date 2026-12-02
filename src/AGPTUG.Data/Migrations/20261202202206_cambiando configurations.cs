using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class cambiandoconfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Asignaciones_EstadoAsignacion_EstadoAsignacionId",
                table: "Asignaciones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EstadoAsignacion",
                table: "EstadoAsignacion");

            migrationBuilder.RenameTable(
                name: "EstadoAsignacion",
                newName: "EstadosAsignaciones");

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "Revisiones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EstadoRevisionId",
                table: "Revisiones",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "EstadoRevisionId1",
                table: "Revisiones",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Piloto",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "EstadosAsignaciones",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EstadosAsignaciones",
                table: "EstadosAsignaciones",
                column: "Id");

            migrationBuilder.InsertData(
                table: "EstadosAsignaciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "Asignado" },
                    { 3, "CambioSugerido" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Revisiones_EstadoRevisionId1",
                table: "Revisiones",
                column: "EstadoRevisionId1");

            migrationBuilder.CreateIndex(
                name: "IX_EstadosAsignaciones_Nombre",
                table: "EstadosAsignaciones",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Asignaciones_EstadosAsignaciones_EstadoAsignacionId",
                table: "Asignaciones",
                column: "EstadoAsignacionId",
                principalTable: "EstadosAsignaciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Revisiones_EstadosRevisiones_EstadoRevisionId1",
                table: "Revisiones",
                column: "EstadoRevisionId1",
                principalTable: "EstadosRevisiones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Asignaciones_EstadosAsignaciones_EstadoAsignacionId",
                table: "Asignaciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Revisiones_EstadosRevisiones_EstadoRevisionId1",
                table: "Revisiones");

            migrationBuilder.DropIndex(
                name: "IX_Revisiones_EstadoRevisionId1",
                table: "Revisiones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EstadosAsignaciones",
                table: "EstadosAsignaciones");

            migrationBuilder.DropIndex(
                name: "IX_EstadosAsignaciones_Nombre",
                table: "EstadosAsignaciones");

            migrationBuilder.DeleteData(
                table: "EstadosAsignaciones",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadosAsignaciones",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EstadosAsignaciones",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "EstadoRevisionId1",
                table: "Revisiones");

            migrationBuilder.RenameTable(
                name: "EstadosAsignaciones",
                newName: "EstadoAsignacion");

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "Revisiones",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EstadoRevisionId",
                table: "Revisiones",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "Piloto",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Propuestas",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "EstadoAsignacion",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EstadoAsignacion",
                table: "EstadoAsignacion",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Asignaciones_EstadoAsignacion_EstadoAsignacionId",
                table: "Asignaciones",
                column: "EstadoAsignacionId",
                principalTable: "EstadoAsignacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
