using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPremiumFieldsSimple : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UyelikTipi",
                table: "Eczane",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "Standart");

            migrationBuilder.AddColumn<DateTime>(
                name: "PremiumBaslangic",
                table: "Eczane",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PremiumBitis",
                table: "Eczane",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UyelikTipi",
                table: "Eczane");

            migrationBuilder.DropColumn(
                name: "PremiumBaslangic",
                table: "Eczane");

            migrationBuilder.DropColumn(
                name: "PremiumBitis",
                table: "Eczane");
        }
    }
}
