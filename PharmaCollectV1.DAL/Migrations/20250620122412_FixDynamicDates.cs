using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixDynamicDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi" },
                values: new object[] { new DateTime(2022, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi" },
                values: new object[] { new DateTime(2025, 6, 13, 15, 22, 50, 223, DateTimeKind.Local).AddTicks(6583), new DateTime(2025, 7, 13, 15, 22, 50, 226, DateTimeKind.Local).AddTicks(8272) });
        }
    }
}
