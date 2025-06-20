using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class güncelleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "SatisIlan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "EczaneTalep",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "EczaneTalep",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "Eczane",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "Eczane",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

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

            migrationBuilder.AddColumn<string>(
                name: "UyelikTipi",
                table: "Eczane",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Bildirimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OkunduMu = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bildirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 40.9769m, 29.0375m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 41.0422m, 29.0084m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 41.0370m, 28.9857m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 41.0214m, 29.0732m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 41.0369m, 28.9784m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 39.9208m, 32.8597m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 39.9500m, 32.8543m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 38.4192m, 27.1287m, null, null, "Standart" });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Latitude", "Longitude", "PremiumBaslangic", "PremiumBitis", "UyelikTipi" },
                values: new object[] { 38.4602m, 27.1567m, null, null, "Standart" });

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_EczaneId",
                table: "Bildirimler",
                column: "EczaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bildirimler");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "SatisIlan");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "EczaneTalep");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "EczaneTalep");

            migrationBuilder.DropColumn(
                name: "PremiumBaslangic",
                table: "Eczane");

            migrationBuilder.DropColumn(
                name: "PremiumBitis",
                table: "Eczane");

            migrationBuilder.DropColumn(
                name: "UyelikTipi",
                table: "Eczane");

            migrationBuilder.AlterColumn<double>(
                name: "Longitude",
                table: "Eczane",
                type: "float",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "Latitude",
                table: "Eczane",
                type: "float",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 40.976900000000001, 29.037500000000001 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 41.042200000000001, 29.008400000000002 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 41.036999999999999, 28.985700000000001 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 41.0214, 29.0732 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 41.036900000000003, 28.978400000000001 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 39.9208, 32.859699999999997 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 39.950000000000003, 32.854300000000002 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 38.419199999999996, 27.128699999999998 });

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Latitude", "Longitude" },
                values: new object[] { 38.4602, 27.156700000000001 });
        }
    }
}
