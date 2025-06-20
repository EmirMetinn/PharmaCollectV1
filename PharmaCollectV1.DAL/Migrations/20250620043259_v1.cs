using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PharmaCollectV1.DAL.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Il",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Il", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IPGirisTakibi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    GirisZaman = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CikisZaman = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPGirisTakibi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IslemTuru",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IslemAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemTuru", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kategori",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategori", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Marka",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marka", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SistemAyar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Anahtar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Deger = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SistemAyar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Surucu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EPosta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlakaNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KullaniciId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surucu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tedarikci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EPosta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tedarikci", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ilce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IlId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilce", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ilce_Il_IlId",
                        column: x => x.IlId,
                        principalTable: "Il",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SistemLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Detay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tablo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IslemTuruId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SistemLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SistemLog_IslemTuru_IslemTuruId",
                        column: x => x.IslemTuruId,
                        principalTable: "IslemTuru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Urun",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PiyasaFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UrunResim = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarkaId = table.Column<int>(type: "int", nullable: false),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urun", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Urun_Kategori_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategori",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Urun_Marka_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Marka",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Eczane",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EczaneAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SahipAdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TicketAdet = table.Column<int>(type: "int", nullable: false),
                    Bakiye = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IlceId = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    KullaniciId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OnaylandiMi = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eczane", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Eczane_Ilce_IlceId",
                        column: x => x.IlceId,
                        principalTable: "Ilce",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SurucuBolgeAtama",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SurucuId = table.Column<int>(type: "int", nullable: false),
                    IlceId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurucuBolgeAtama", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurucuBolgeAtama_Ilce_IlceId",
                        column: x => x.IlceId,
                        principalTable: "Ilce",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SurucuBolgeAtama_Surucu_SurucuId",
                        column: x => x.SurucuId,
                        principalTable: "Surucu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "YakinIlce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IlceId = table.Column<int>(type: "int", nullable: false),
                    YakinIlceId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YakinIlce", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YakinIlce_Ilce_IlceId",
                        column: x => x.IlceId,
                        principalTable: "Ilce",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ihale",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HedefMiktar = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KapanisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UrunIhaleFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PiyasaFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinimumKatilim = table.Column<int>(type: "int", nullable: false),
                    MaksimumMiktar = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    TedarikciId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ihale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ihale_Tedarikci_TedarikciId",
                        column: x => x.TedarikciId,
                        principalTable: "Tedarikci",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ihale_Urun_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EczaneTalep",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OnaylandiMi = table.Column<bool>(type: "bit", nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EczaneTalep", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EczaneTalep_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EczaneTalep_Urun_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OdemeGecmisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OdemeSekli = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IslemKod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemeGecmisi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OdemeGecmisi_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PremiumUyelik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PremiumUyelik", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PremiumUyelik_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SatisIlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    SonKullanmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YayinAcilisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatisIlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SatisIlan_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SatisIlan_Urun_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IhaleIlce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IhaleId = table.Column<int>(type: "int", nullable: false),
                    IlceId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IhaleIlce", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IhaleIlce_Ihale_IhaleId",
                        column: x => x.IhaleId,
                        principalTable: "Ihale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IhaleIlce_Ilce_IlceId",
                        column: x => x.IlceId,
                        principalTable: "Ilce",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IhaleKatilim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TalepMiktar = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    IhaleId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IhaleKatilim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IhaleKatilim_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IhaleKatilim_Ihale_IhaleId",
                        column: x => x.IhaleId,
                        principalTable: "Ihale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakiyeIslem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OdemeGecmisiId = table.Column<int>(type: "int", nullable: true),
                    EczaneId = table.Column<int>(type: "int", nullable: false),
                    IslemTuruId = table.Column<int>(type: "int", nullable: false),
                    IslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakiyeIslem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakiyeIslem_Eczane_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "Eczane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BakiyeIslem_IslemTuru_IslemTuruId",
                        column: x => x.IslemTuruId,
                        principalTable: "IslemTuru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BakiyeIslem_OdemeGecmisi_OdemeGecmisiId",
                        column: x => x.OdemeGecmisiId,
                        principalTable: "OdemeGecmisi",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Teslimat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeslimEdildiMi = table.Column<bool>(type: "bit", nullable: false),
                    TeslimatTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    IhaleKatilimId = table.Column<int>(type: "int", nullable: false),
                    SurucuId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teslimat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teslimat_IhaleKatilim_IhaleKatilimId",
                        column: x => x.IhaleKatilimId,
                        principalTable: "IhaleKatilim",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teslimat_Surucu_SurucuId",
                        column: x => x.SurucuId,
                        principalTable: "Surucu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Il",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "İstanbul", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 2, "Ankara", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 3, "İzmir", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IslemTuru",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IslemAdi", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bakiye Yükleme", 1, null },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "İhale Katılım Ödemesi", 1, null },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Premium Üyelik Ödemesi", 1, null },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "İade", 1, null }
                });

            migrationBuilder.InsertData(
                table: "Kategori",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Ağrı Kesiciler", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 2, "Antibiyotikler", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 3, "Vitaminler", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Marka",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Novartis", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 2, "Bayer", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 3, "Pfizer", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 4, "Roche", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "SistemAyar",
                columns: new[] { "Id", "Aciklama", "Anahtar", "CreatedDate", "Deger", "DeletedDate", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Site başlığı", "SiteBaslik", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PharmaCollect", null, 1, null },
                    { 2, "İletişim telefon numarası", "IletisimTelefon", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0212 123 45 67", null, 1, null },
                    { 3, "İletişim e-posta adresi", "IletisimEposta", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@pharmacollect.com", null, 1, null },
                    { 4, "Premium üyelik ücreti", "PremiumUyelikUcret", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "1000", null, 1, null },
                    { 5, "Google Maps API Anahtarı", "GoogleMapsApiKey", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "AIzaSyCGLIlkCFEl82GHXUYkKtCEJLK2eXiJWfI", null, 1, null },
                    { 6, "Gemini AI API Anahtarı", "GeminiApiKey", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "AIzaSyANpYe4ItOa9qweyvy5oLPHbjqKSxp54QY", null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Surucu",
                columns: new[] { "Id", "AdSoyad", "CreatedDate", "DeletedDate", "EPosta", "KullaniciId", "PlakaNo", "Status", "Telefon", "UpdatedDate" },
                values: new object[] { 1, "Demo Sürücü", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "demo@test.com", null, "34 ABC 123", 1, "05551234567", null });

            migrationBuilder.InsertData(
                table: "Tedarikci",
                columns: new[] { "Id", "Ad", "Adres", "CreatedDate", "DeletedDate", "EPosta", "Status", "Telefon", "UpdatedDate" },
                values: new object[] { 1, "MedPharma", "Organize Sanayi Bölgesi, 34555 İstanbul", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "info@medpharma.com", 1, "02163334444", null });

            migrationBuilder.InsertData(
                table: "Ilce",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "IlId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Kadıköy", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 2, "Beşiktaş", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 3, "Şişli", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 4, "Üsküdar", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 5, "Beyoğlu", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, null },
                    { 6, "Çankaya", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null },
                    { 7, "Keçiören", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null },
                    { 8, "Yenimahalle", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, null },
                    { 9, "Konak", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, null },
                    { 10, "Karşıyaka", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, null },
                    { 11, "Bornova", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Urun",
                columns: new[] { "Id", "Ad", "CreatedDate", "DeletedDate", "KategoriId", "MarkaId", "PiyasaFiyati", "Status", "UpdatedDate", "UrunResim" },
                values: new object[,]
                {
                    { 1, "Aspirin", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 2, 25.50m, 1, null, "aspirin.jpg" },
                    { 2, "Amoksisilin", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 3, 45.75m, 1, null, "amoksisilin.jpg" },
                    { 3, "Multivitamin", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, 60.00m, 1, null, "multivitamin.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Eczane",
                columns: new[] { "Id", "Adres", "Bakiye", "CreatedDate", "DeletedDate", "EczaneAdi", "IlceId", "KullaniciId", "Latitude", "Longitude", "SahipAdSoyad", "Status", "Telefon", "TicketAdet", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Bağdat Caddesi No:385, Selamiali Mahallesi, 34744 Kadıköy/İstanbul", 5000m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Sağlık Eczanesi", 1, null, 40.976900000000001, 29.037500000000001, "Ahmet Yılmaz", 1, "02161234567", 10, null },
                    { 2, "Barbaros Bulvarı No:145, Yıldız Mahallesi, 34349 Beşiktaş/İstanbul", 7500m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Hayat Eczanesi", 2, null, 41.042200000000001, 29.008400000000002, "Mehmet Demir", 1, "02122345678", 15, null },
                    { 3, "Halaskargazi Caddesi No:278, Harbiye Mahallesi, 34367 Şişli/İstanbul", 3000m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Merkez Eczanesi", 3, null, 41.036999999999999, 28.985700000000001, "Ayşe Kaya", 1, "02123456789", 5, null },
                    { 4, "Hakimiyeti Milliye Caddesi No:56, Doğancılar Mahallesi, 34664 Üsküdar/İstanbul", 4500m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Şifa Eczanesi", 4, null, 41.0214, 29.0732, "Fatma Şahin", 1, "02164567890", 8, null },
                    { 5, "İstiklal Caddesi No:212, Asmalımescit Mahallesi, 34430 Beyoğlu/İstanbul", 6000m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "İstiklal Eczanesi", 5, null, 41.036900000000003, 28.978400000000001, "Ali Öztürk", 1, "02125678901", 12, null },
                    { 6, "Tunalı Hilmi Caddesi No:125, Kavaklıdere Mahallesi, 06700 Çankaya/Ankara", 4200m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Başkent Eczanesi", 6, null, 39.9208, 32.859699999999997, "Zeynep Arslan", 1, "03124567890", 8, null },
                    { 7, "Atatürk Bulvarı No:89, Keçiören Merkez Mahallesi, 06280 Keçiören/Ankara", 3800m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Anadolu Eczanesi", 7, null, 39.950000000000003, 32.854300000000002, "Hasan Kılıç", 1, "03125678901", 6, null },
                    { 8, "Alsancak Caddesi No:67, Alsancak Mahallesi, 35220 Konak/İzmir", 5500m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Ege Eczanesi", 9, null, 38.419199999999996, 27.128699999999998, "Elif Çelik", 1, "02323456789", 11, null },
                    { 9, "Bostanlı Caddesi No:234, Bostanlı Mahallesi, 35590 Karşıyaka/İzmir", 4800m, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kordon Eczanesi", 10, null, 38.4602, 27.156700000000001, "Murat Özkan", 1, "02324567890", 9, null }
                });

            migrationBuilder.InsertData(
                table: "Ihale",
                columns: new[] { "Id", "BaslangicTarihi", "BitisTarihi", "CreatedDate", "DeletedDate", "Durum", "HedefMiktar", "KapanisTarihi", "MaksimumMiktar", "MinimumKatilim", "PiyasaFiyati", "Status", "TedarikciId", "UpdatedDate", "UrunId", "UrunIhaleFiyati" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1000, new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 200, 5, 25.50m, 1, 1, null, 1, 20.00m },
                    { 2, new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 500, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 150, 3, 45.75m, 1, 1, null, 2, 40.00m },
                    { 3, new DateTime(2023, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 800, new DateTime(2023, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 180, 4, 60.00m, 1, 1, null, 3, 55.00m }
                });

            migrationBuilder.InsertData(
                table: "SurucuBolgeAtama",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IlceId", "Status", "SurucuId", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, 1, null },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, 1, null },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, 1, null },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 1, 1, null },
                    { 5, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 1, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IhaleIlce",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IhaleId", "IlceId", "Status", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, 1, null },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 2, 1, null },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 3, 1, null },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 3, 1, null },
                    { 5, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 4, 1, null },
                    { 6, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 1, 1, null },
                    { 7, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 5, 1, null }
                });

            migrationBuilder.InsertData(
                table: "IhaleKatilim",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Durum", "EczaneId", "IhaleId", "Status", "TalepMiktar", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, 1, 1, 200, null },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 2, 1, 1, 150, null },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1, 3, 1, 100, null },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 5, 3, 1, 120, null }
                });

            migrationBuilder.InsertData(
                table: "Teslimat",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Durum", "IhaleKatilimId", "OlusturulmaTarihi", "Status", "SurucuId", "TeslimEdildiMi", "TeslimatTarihi", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, new DateTime(2023, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, false, new DateTime(2023, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 2, new DateTime(2023, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, false, new DateTime(2023, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 3, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 3, new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, false, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 4, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 4, new DateTime(2023, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, false, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BakiyeIslem_EczaneId",
                table: "BakiyeIslem",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_BakiyeIslem_IslemTuruId",
                table: "BakiyeIslem",
                column: "IslemTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_BakiyeIslem_OdemeGecmisiId",
                table: "BakiyeIslem",
                column: "OdemeGecmisiId");

            migrationBuilder.CreateIndex(
                name: "IX_Eczane_IlceId",
                table: "Eczane",
                column: "IlceId");

            migrationBuilder.CreateIndex(
                name: "IX_EczaneTalep_EczaneId",
                table: "EczaneTalep",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_EczaneTalep_UrunId",
                table: "EczaneTalep",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_Ihale_TedarikciId",
                table: "Ihale",
                column: "TedarikciId");

            migrationBuilder.CreateIndex(
                name: "IX_Ihale_UrunId",
                table: "Ihale",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleIlce_IhaleId",
                table: "IhaleIlce",
                column: "IhaleId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleIlce_IlceId",
                table: "IhaleIlce",
                column: "IlceId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleKatilim_EczaneId",
                table: "IhaleKatilim",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleKatilim_IhaleId",
                table: "IhaleKatilim",
                column: "IhaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Ilce_IlId",
                table: "Ilce",
                column: "IlId");

            migrationBuilder.CreateIndex(
                name: "IX_OdemeGecmisi_EczaneId",
                table: "OdemeGecmisi",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumUyelik_EczaneId",
                table: "PremiumUyelik",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_SatisIlan_EczaneId",
                table: "SatisIlan",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_SatisIlan_UrunId",
                table: "SatisIlan",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_SistemLog_IslemTuruId",
                table: "SistemLog",
                column: "IslemTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_SurucuBolgeAtama_IlceId",
                table: "SurucuBolgeAtama",
                column: "IlceId");

            migrationBuilder.CreateIndex(
                name: "IX_SurucuBolgeAtama_SurucuId",
                table: "SurucuBolgeAtama",
                column: "SurucuId");

            migrationBuilder.CreateIndex(
                name: "IX_Teslimat_IhaleKatilimId",
                table: "Teslimat",
                column: "IhaleKatilimId");

            migrationBuilder.CreateIndex(
                name: "IX_Teslimat_SurucuId",
                table: "Teslimat",
                column: "SurucuId");

            migrationBuilder.CreateIndex(
                name: "IX_Urun_KategoriId",
                table: "Urun",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Urun_MarkaId",
                table: "Urun",
                column: "MarkaId");

            migrationBuilder.CreateIndex(
                name: "IX_YakinIlce_IlceId",
                table: "YakinIlce",
                column: "IlceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BakiyeIslem");

            migrationBuilder.DropTable(
                name: "EczaneTalep");

            migrationBuilder.DropTable(
                name: "IhaleIlce");

            migrationBuilder.DropTable(
                name: "IPGirisTakibi");

            migrationBuilder.DropTable(
                name: "PremiumUyelik");

            migrationBuilder.DropTable(
                name: "SatisIlan");

            migrationBuilder.DropTable(
                name: "SistemAyar");

            migrationBuilder.DropTable(
                name: "SistemLog");

            migrationBuilder.DropTable(
                name: "SurucuBolgeAtama");

            migrationBuilder.DropTable(
                name: "Teslimat");

            migrationBuilder.DropTable(
                name: "YakinIlce");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "OdemeGecmisi");

            migrationBuilder.DropTable(
                name: "IslemTuru");

            migrationBuilder.DropTable(
                name: "IhaleKatilim");

            migrationBuilder.DropTable(
                name: "Surucu");

            migrationBuilder.DropTable(
                name: "Eczane");

            migrationBuilder.DropTable(
                name: "Ihale");

            migrationBuilder.DropTable(
                name: "Ilce");

            migrationBuilder.DropTable(
                name: "Tedarikci");

            migrationBuilder.DropTable(
                name: "Urun");

            migrationBuilder.DropTable(
                name: "Il");

            migrationBuilder.DropTable(
                name: "Kategori");

            migrationBuilder.DropTable(
                name: "Marka");
        }
    }
}
