using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialLiteracy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFieldBankType1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Banks_UserId",
                table: "Banks");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_UserId_Name",
                table: "Banks",
                columns: new[] { "UserId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Banks_UserId_Name",
                table: "Banks");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_UserId",
                table: "Banks",
                column: "UserId");
        }
    }
}
