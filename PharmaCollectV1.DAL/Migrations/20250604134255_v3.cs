using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Il",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "İstanbul", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 2, "Ankara", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 3, "İzmir", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IslemTuru",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IslemAdi", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Bakiye Yükleme", 1, null },
                    { 2, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "İhale Katılım Ödemesi", 1, null },
                    { 3, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Premium Üyelik Ödemesi", 1, null },
                    { 4, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "İade", 1, null }
                });

            migrationBuilder.InsertData(
                table: "Kategori",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Ağrı Kesiciler", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 2, "Antibiyotikler", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 3, "Vitaminler", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Marka",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Novartis", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 2, "Bayer", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 3, "Pfizer", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null },
                    { 4, "Roche", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "SistemAyar",
                columns: new[] { "Id", "Aciklama", "Anahtar", "CreatedDate", "Deger", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Site başlığı", "SiteBaslik", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "PharmaCollect", null, 1, null },
                    { 2, "İletişim telefon numarası", "IletisimTelefon", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "0212 123 45 67", null, 1, null },
                    { 3, "İletişim e-posta adresi", "IletisimEposta", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "info@pharmacollect.com", null, 1, null },
                    { 4, "Premium üyelik ücreti", "PremiumUyelikUcret", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "1000", null, 1, null },
                    { 5, "Google Maps API Anahtarı", "GoogleMapsApiKey", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "AIzaSyCGLIlkCFEl82GHXUYkKtCEJLK2eXiJWfI", null, 1, null },
                    { 6, "Gemini AI API Anahtarı", "GeminiApiKey", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), "AIzaSyANpYe4ItOa9qweyvy5oLPHbjqKSxp54QY", null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Surucu",
                columns: new[] { "Id", "AdSoyad", "CreatedDate", "DeletedDate", "Status", "Telefon", "UpdatedDate" },
                values: new object[] { 1, "Demo Sürücü", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, "05551234567", null });

            migrationBuilder.InsertData(
                table: "Tedarikci",
                columns: new[] { "Id", "Ad", "Adres", "CreatedDate", "DeletedDate", "EPosta", "Status", "Telefon", "UpdatedDate" },
                values: new object[] { 1, "MedPharma", "Organize Sanayi Bölgesi, 34555 İstanbul", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "info@medpharma.com", 1, "02163334444", null });

            migrationBuilder.InsertData(
                table: "Ilce",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "IlId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Kadıköy", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, null },
                    { 2, "Beşiktaş", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, null },
                    { 3, "Şişli", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, null },
                    { 4, "Üsküdar", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, null },
                    { 5, "Beyoğlu", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Urun",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "KategoriId", "MarkaId", "PiyasaFiyati", "Status", "UpdatedDate", "UrunResim" },
                values: new object[,]
                {
                    { 1, "Aspirin", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 2, 25.50m, 1, null, "aspirin.jpg" },
                    { 2, "Amoksisilin", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 2, 3, 45.75m, 1, null, "amoksisilin.jpg" },
                    { 3, "Multivitamin", new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 3, 1, 60.00m, 1, null, "multivitamin.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Eczane",
                columns: new[] { "Id", "Adres", "Bakiye", "CreatedDate", "DeletedDate", "EczaneAdi", "IlceId", "SahipAdSoyad", "Status", "Telefon", "TicketAdet", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Bağdat Caddesi No:123, Kadıköy", 5000m, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Sağlık Eczanesi", 1, "Ahmet Yılmaz", 1, "02161234567", 10, null },
                    { 2, "Barbaros Bulvarı No:45, Beşiktaş", 7500m, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Hayat Eczanesi", 2, "Mehmet Demir", 1, "02122345678", 15, null },
                    { 3, "Halaskargazi Caddesi No:78, Şişli", 3000m, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Merkez Eczanesi", 3, "Ayşe Kaya", 1, "02123456789", 5, null },
                    { 4, "Mimar Sinan Caddesi No:12, Üsküdar", 4500m, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "Şifa Eczanesi", 4, "Fatma Şahin", 1, "02164567890", 8, null },
                    { 5, "İstiklal Caddesi No:56, Beyoğlu", 6000m, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, "İstiklal Eczanesi", 5, "Ali Öztürk", 1, "02125678901", 12, null }
                });

            migrationBuilder.InsertData(
                table: "Ihale",
                columns: new[] { "Id", "BaslangicTarihi", "BitisTarihi", "CreatedDate", "DeletedDate", "HedefMiktar", "KapanisTarihi", "MaksimumMiktar", "MinimumKatilim", "PiyasaFiyati", "Status", "TedarikciId", "UpdatedDate", "UrunId", "UrunIhaleFiyati" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 5, 25, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 1, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 25, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1000, new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 200, 5, 25.50m, 1, 1, null, 1, 20.00m },
                    { 2, new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 9, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 500, new DateTime(2025, 6, 6, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 150, 3, 45.75m, 1, 1, null, 2, 40.00m },
                    { 3, new DateTime(2025, 5, 27, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 27, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 800, new DateTime(2025, 6, 1, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 180, 4, 60.00m, 1, 1, null, 3, 55.00m }
                });

            migrationBuilder.InsertData(
                table: "SurucuBolgeAtama",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IlceId", "Status", "SurucuId", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, 1, null },
                    { 2, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 2, 1, 1, null },
                    { 3, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 3, 1, 1, null },
                    { 4, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 4, 1, 1, null },
                    { 5, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 5, 1, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IhaleIlce",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IhaleId", "IlceId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, 1, null },
                    { 2, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 2, 1, null },
                    { 3, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 3, 1, null },
                    { 4, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 2, 3, 1, null },
                    { 5, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 2, 4, 1, null },
                    { 6, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 3, 1, 1, null },
                    { 7, new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 3, 5, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IhaleKatilim",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "EczaneId", "IhaleId", "Status", "TalepMiktar", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 5, 26, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, 1, 200, null },
                    { 2, new DateTime(2025, 5, 26, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 2, 1, 1, 150, null },
                    { 3, new DateTime(2025, 5, 28, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 3, 1, 100, null },
                    { 4, new DateTime(2025, 5, 28, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 5, 3, 1, 120, null }
                });

            migrationBuilder.InsertData(
                table: "Teslimat",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Durum", "IhaleKatilimId", "OlusturulmaTarihi", "Status", "SurucuId", "TeslimEdildiMi", "TeslimatTarihi", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 1, new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 1, 1, false, new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Local), null },
                    { 2, new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 2, new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 1, 1, false, new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Local), null },
                    { 3, new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 3, new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 1, 1, false, new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Local), null },
                    { 4, new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), null, 1, 4, new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), 1, 1, false, new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Local), null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4);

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
                table: "Il",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2);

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
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 1);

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
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2);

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
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1);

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
        }
    }
}
