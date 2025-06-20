using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Seed_BakiyeIslem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BakiyeIslem",
                columns: new[] { "Id", "Aciklama", "CreatedDate", "DeletedDate", "EczaneId", "IslemTarihi", "IslemTuruId", "OdemeGecmisiId", "Status", "Tutar", "UpdatedDate" },
                values: new object[,]
                {
                    { 5, "Test bakiye yüklemesi", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, new DateTime(2022, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, 1500m, null },
                    { 6, "Premium üyelik aktivasyonu", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, new DateTime(2022, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 1, 3000m, null },
                    { 7, "İhale katılım bedeli", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, new DateTime(2022, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 1, -750m, null },
                    { 8, "Sistem bonusu", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, new DateTime(2022, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, 2000m, null }
                });

            migrationBuilder.UpdateData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi" },
                values: new object[] { new DateTime(2025, 6, 13, 15, 22, 50, 223, DateTimeKind.Local).AddTicks(6583), new DateTime(2025, 7, 13, 15, 22, 50, 226, DateTimeKind.Local).AddTicks(8272) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi" },
                values: new object[] { new DateTime(2025, 6, 13, 15, 1, 23, 649, DateTimeKind.Local).AddTicks(1534), new DateTime(2025, 7, 13, 15, 1, 23, 655, DateTimeKind.Local).AddTicks(6546) });
        }
    }
}
