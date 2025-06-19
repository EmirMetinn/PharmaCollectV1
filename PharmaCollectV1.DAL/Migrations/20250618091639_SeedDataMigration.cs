using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Il",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "İstanbul", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 2, "Ankara", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 3, "İzmir", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Kategori",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Antibiyotik", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 2, "Ağrı Kesici", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 3, "Vitamin", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 4, "Soğuk Algınlığı", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Marka",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Pfizer", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 2, "Bayer", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 3, "Novartis", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 4, "Roche", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null },
                    { 5, "Eczacıbaşı", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Tedarikci",
                columns: new[] { "Id", "Ad", "Adres", "CreatedDate", "DeletedDate", "EPosta", "Status", "Telefon", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Medikal Tedarik A.Ş.", "İstanbul Merkez", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "info@medikaltedarik.com", 1, "0212-555-0101", null },
                    { 2, "Pharma Dağıtım Ltd.", "Ankara Çankaya", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "satış@pharmadagitim.com", 1, "0312-555-0202", null },
                    { 3, "Sağlık Tedarik San. Tic.", "İzmir Konak", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "bilgi@sagliktedarik.com", 1, "0232-555-0303", null }
                });

            migrationBuilder.InsertData(
                table: "Ilce",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "IlId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Kadıköy", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, null },
                    { 2, "Beşiktaş", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, null },
                    { 3, "Şişli", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, null },
                    { 4, "Çankaya", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 1, null },
                    { 5, "Keçiören", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 1, null },
                    { 6, "Konak", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 1, null },
                    { 7, "Karşıyaka", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Urun",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "KategoriId", "MarkaId", "PiyasaFiyati", "Status", "UpdatedDate", "UrunResim" },
                values: new object[,]
                {
                    { 1, "Augmentin 625mg", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, 45.50m, 1, null, "augmentin.jpg" },
                    { 2, "Aspirin 100mg", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 2, 12.75m, 1, null, "aspirin.jpg" },
                    { 3, "Supradyn Tablet", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 2, 67.20m, 1, null, "supradyn.jpg" },
                    { 4, "Parol 500mg", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 5, 8.90m, 1, null, "parol.jpg" },
                    { 5, "Tylol Hot", new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 4, 3, 23.40m, 1, null, "tylol.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Eczane",
                columns: new[] { "Id", "Adres", "Bakiye", "CreatedDate", "DeletedDate", "EczaneAdi", "IlceId", "SahipAdSoyad", "Status", "Telefon", "TicketAdet", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Kadıköy Merkez", 1500.00m, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "Şifa Eczanesi", 1, "Ahmet Yılmaz", 1, "0216-555-1001", 50, null },
                    { 2, "Beşiktaş Merkez", 2300.00m, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "Sağlık Eczanesi", 2, "Fatma Kaya", 1, "0212-555-1002", 75, null },
                    { 3, "Çankaya Merkez", 980.00m, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "Hayat Eczanesi", 4, "Mehmet Demir", 1, "0312-555-1003", 30, null },
                    { 4, "Konak Merkez", 1750.00m, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "Merkez Eczanesi", 6, "Ayşe Öztürk", 1, "0232-555-1004", 60, null },
                    { 5, "Şişli Merkez", 1200.00m, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, "Yeni Eczane", 3, "Ali Çelik", 1, "0212-555-1005", 40, null }
                });

            migrationBuilder.InsertData(
                table: "Ihale",
                columns: new[] { "Id", "BaslangicTarihi", "BitisTarihi", "CreatedDate", "DeletedDate", "HedefMiktar", "KapanisTarihi", "MaksimumMiktar", "MinimumKatilim", "PiyasaFiyati", "Status", "TedarikciId", "UpdatedDate", "UrunId", "UrunIhaleFiyati" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 13, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 3, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1000, new DateTime(2025, 6, 28, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663), 200, 5, 45.50m, 1, 1, null, 1, 40.00m },
                    { 2, new DateTime(2025, 6, 14, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 5, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2000, new DateTime(2025, 6, 30, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663), 300, 10, 12.75m, 1, 2, null, 2, 10.50m },
                    { 3, new DateTime(2025, 6, 15, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 6, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 500, new DateTime(2025, 7, 1, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663), 100, 3, 67.20m, 1, 1, null, 3, 60.00m },
                    { 4, new DateTime(2025, 6, 11, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 2, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1500, new DateTime(2025, 6, 27, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663), 250, 8, 8.90m, 1, 3, null, 4, 7.50m }
                });

            migrationBuilder.InsertData(
                table: "IhaleIlce",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IhaleId", "IlceId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, 1, null },
                    { 2, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 2, 1, null },
                    { 3, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 3, 1, null },
                    { 4, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 4, 1, null },
                    { 5, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 5, 1, null },
                    { 6, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 6, 1, null },
                    { 7, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 7, 1, null },
                    { 8, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 4, 1, 1, null },
                    { 9, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 4, 4, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IhaleKatilim",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "EczaneId", "IhaleId", "Status", "TalepMiktar", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 1, 1, 50, null },
                    { 2, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 2, 1, 1, 75, null },
                    { 3, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 5, 1, 1, 40, null },
                    { 4, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 2, 1, 100, null },
                    { 5, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 4, 3, 1, 30, null },
                    { 6, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 1, 4, 1, 80, null },
                    { 7, new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), null, 3, 4, 1, 60, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
