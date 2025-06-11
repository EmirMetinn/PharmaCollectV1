using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class v4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2023, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Eczane",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 5, 25, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 1, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 25, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 9, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 30, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 6, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345) });

            migrationBuilder.UpdateData(
                table: "Ihale",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BaslangicTarihi", "BitisTarihi", "CreatedDate", "KapanisTarihi" },
                values: new object[] { new DateTime(2025, 5, 27, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 5, 27, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 1, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345) });

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleIlce",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 5, 26, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 5, 26, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 5, 28, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IhaleKatilim",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 5, 28, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Il",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ilce",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "IslemTuru",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Kategori",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Marka",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SistemAyar",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Surucu",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "SurucuBolgeAtama",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Tedarikci",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 2, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Teslimat",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "OlusturulmaTarihi", "TeslimatTarihi" },
                values: new object[] { new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 3, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345), new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Urun",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 6, 4, 16, 42, 55, 292, DateTimeKind.Local).AddTicks(3345));
        }
    }
}
