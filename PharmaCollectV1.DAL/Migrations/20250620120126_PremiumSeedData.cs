using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class PremiumSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BakiyeIslem",
                columns: new[] { "Id", "Aciklama", "CreatedDate", "DeletedDate", "EczaneId", "IslemTarihi", "IslemTuruId", "OdemeGecmisiId", "Status", "Tutar", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Bakiye yükleme", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, 1000m, null },
                    { 2, "Premium üyelik ödemesi", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, new DateTime(2022, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 1, 2500m, null },
                    { 3, "İhale katılım ödemesi", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, new DateTime(2022, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 1, -500m, null },
                    { 4, "İade işlemi", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, new DateTime(2022, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 1, 750m, null }
                });

            migrationBuilder.InsertData(
                table: "PremiumUyelik",
                columns: new[] { "Id", "AktifMi", "BaslangicTarihi", "BitisTarihi", "CreatedDate", "DeletedDate", "EczaneId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2025, 6, 13, 15, 1, 23, 649, DateTimeKind.Local).AddTicks(1534), new DateTime(2025, 7, 13, 15, 1, 23, 655, DateTimeKind.Local).AddTicks(6546), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 2, true, new DateTime(2022, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null },
                    { 3, false, new DateTime(2022, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, null }
                });

            migrationBuilder.InsertData(
                table: "YakinIlce",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IlceId", "Status", "UpdatedDate", "YakinIlceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null, 4 },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null, 5 },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null, 3 },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null, 5 },
                    { 5, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, null, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BakiyeIslem",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PremiumUyelik",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "YakinIlce",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "YakinIlce",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "YakinIlce",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "YakinIlce",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "YakinIlce",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
