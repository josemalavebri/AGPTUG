using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPTUG.Data.Migrations
{
    /// <inheritdoc />
    public partial class Credenciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "AQAAAAIAAYagAAAAEIar9NM2Slog3UcfM1PqQk4J8oKADYi0sztIeq4sIXSCa9r/8mHXHAJLb9m6cmlGPA==");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "ContrasenaHash",
                value: "HAQAAAAIAAYagAAAAENzyv2KXfnz+tWJhYliovFSwOsYQEnkoGz841V5O/sNyTCt2yjWrEMRjttoK92fr7Q==");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 3,
                column: "ContrasenaHash",
                value: "AQAAAAIAAYagAAAAEK36ETluH2mk2ZUfMtZu1LFrcea8HnjelzXQZgm2SkdmO1TxRvJPd1XEtcopLv4hvA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "ContrasenaHash",
                value: "HASH_DE_PRUEBA_NO_UTILIZAR");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "ContrasenaHash",
                value: "HASH_DE_PRUEBA_NO_UTILIZAR");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 3,
                column: "ContrasenaHash",
                value: "HASH_DE_PRUEBA_NO_UTILIZAR");
        }
    }
}
