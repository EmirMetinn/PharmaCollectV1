using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddAciklamaToSatisIlan : Migration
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

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 13, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7756), new DateTime(2025, 7, 3, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7872), new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), new DateTime(2025, 6, 28, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 14, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7756), new DateTime(2025, 7, 5, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7872), new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), new DateTime(2025, 6, 30, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 15, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7756), new DateTime(2025, 7, 6, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7872), new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), new DateTime(2025, 7, 1, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 11, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7756), new DateTime(2025, 7, 2, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7872), new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), new DateTime(2025, 6, 27, 12, 57, 39, 434, DateTimeKind.Local).AddTicks(7868) });

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.InsertData(
                table: "Surucu",
                columns: new[] { "Id", "AdSoyad", "CreatedDate", "DeletedDate", "Status", "Telefon", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Murat Kaya", new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, "0532-111-2233", null },
                    { 2, "Hasan Demir", new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, "0533-222-3344", null },
                    { 3, "Osman Çelik", new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, "0534-333-4455", null },
                    { 4, "Kemal Yıldız", new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, "0535-444-5566", null }
                });

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737));

            migrationBuilder.InsertData(
                table: "Teslimat",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Durum", "IhaleKatilimId", "OlusturulmaTarihi", "Status", "SurucuId", "TeslimEdildiMi", "TeslimatTarihi", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 2, 1, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 1, false, new DateTime(2025, 6, 19, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 2, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 3, 6, new DateTime(2025, 6, 15, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 2, true, new DateTime(2025, 6, 17, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 3, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, 2, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 1, false, new DateTime(2025, 6, 20, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 4, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 2, 4, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 3, false, new DateTime(2025, 6, 21, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 5, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 1, 7, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 4, false, new DateTime(2025, 6, 22, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 6, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 2, 5, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 2, false, new DateTime(2025, 6, 20, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null },
                    { 7, new DateTime(2025, 6, 18, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), null, 3, 3, new DateTime(2025, 6, 16, 12, 57, 39, 431, DateTimeKind.Local).AddTicks(1737), 1, 3, true, new DateTime(2025, 6, 18, 12, 57, 39, 435, DateTimeKind.Local).AddTicks(2322), null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "SatisIlan");

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 13, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 3, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), new DateTime(2025, 6, 28, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 14, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 5, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), new DateTime(2025, 6, 30, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 15, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 6, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), new DateTime(2025, 7, 1, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 6, 11, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 7, 2, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4666), new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902), new DateTime(2025, 6, 27, 12, 16, 38, 273, DateTimeKind.Local).AddTicks(4663) });

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 18, 12, 16, 38, 269, DateTimeKind.Local).AddTicks(9902));
        }
    }
}
