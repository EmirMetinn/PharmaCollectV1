using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "IhaleKatilim",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "Ihale",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1,
                column: "Durum",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2,
                column: "Durum",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3,
                column: "Durum",
                value: 2);

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1,
                column: "Durum",
                value: 2);

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2,
                column: "Durum",
                value: 2);

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3,
                column: "Durum",
                value: 2);

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4,
                column: "Durum",
                value: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Durum",
                table: "IhaleKatilim");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Ihale");
        }
    }
}
