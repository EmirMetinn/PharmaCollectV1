using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.DAL.Context
{
    public class PharmaCollectDbContext : DbContext
    {
        public PharmaCollectDbContext(DbContextOptions<PharmaCollectDbContext> options) : base(options) { }

        public DbSet<Eczane> Eczane { get; set; }
        public DbSet<Surucu> Surucu { get; set; }
        public DbSet<Tedarikci> Tedarikci { get; set; }
        public DbSet<PremiumUyelik> PremiumUyelik { get; set; }
        public DbSet<Il> Il { get; set; }
        public DbSet<Ilce> Ilce { get; set; }
        public DbSet<YakinIlce> YakinIlce { get; set; }
        public DbSet<SurucuBolgeAtama> SurucuBolgeAtama { get; set; }
        public DbSet<Urun> Urun { get; set; }
        public DbSet<Marka> Marka { get; set; }
        public DbSet<Kategori> Kategori { get; set; }
        public DbSet<Ihale> Ihale { get; set; }
        public DbSet<IhaleKatilim> IhaleKatilim { get; set; }
        public DbSet<EczaneTalep> EczaneTalep { get; set; }
        public DbSet<IhaleIlce> IhaleIlce{ get; set; }
        public DbSet<Teslimat> Teslimat { get; set; }
        public DbSet<IPGirisTakibi> IPGirisTakibi { get; set; }
        public DbSet<OdemeGecmisi> OdemeGecmisi { get; set; }
        public DbSet<SatisIlan> SatisIlan { get; set; }
        public DbSet<SistemLog> SistemLog { get; set; }
        public DbSet<SistemAyar> SistemAyar { get; set; }
        public DbSet<BakiyeIslem> BakiyeIslem { get; set; }
        public DbSet<IslemTuru> IslemTuru{ get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // İlişki ve konfigürasyonlar burada yapılabilir.
            modelBuilder.Entity<Teslimat>()
            .HasOne(t => t.Surucu)
            .WithMany(s => s.Teslimatlar)
            .HasForeignKey(t => t.SurucuId)
            .OnDelete(DeleteBehavior.Restrict);

            // Seed Data - Static tarihler kullanılıyor
            var now = new DateTime(2024, 6, 18, 12, 0, 0);

            // İller
            modelBuilder.Entity<Il>().HasData(
                new Il { Id = 1, Ad = "İstanbul", CreatedDate = now, Status = DataStatus.Created },
                new Il { Id = 2, Ad = "Ankara", CreatedDate = now, Status = DataStatus.Created },
                new Il { Id = 3, Ad = "İzmir", CreatedDate = now, Status = DataStatus.Created }
            );

            // İlçeler
            modelBuilder.Entity<Ilce>().HasData(
                new Ilce { Id = 1, Ad = "Kadıköy", IlId = 1, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 2, Ad = "Beşiktaş", IlId = 1, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 3, Ad = "Şişli", IlId = 1, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 4, Ad = "Çankaya", IlId = 2, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 5, Ad = "Keçiören", IlId = 2, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 6, Ad = "Konak", IlId = 3, CreatedDate = now, Status = DataStatus.Created },
                new Ilce { Id = 7, Ad = "Karşıyaka", IlId = 3, CreatedDate = now, Status = DataStatus.Created }
            );

            // Kategoriler
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Antibiyotik", CreatedDate = now, Status = DataStatus.Created },
                new Kategori { Id = 2, Ad = "Ağrı Kesici", CreatedDate = now, Status = DataStatus.Created },
                new Kategori { Id = 3, Ad = "Vitamin", CreatedDate = now, Status = DataStatus.Created },
                new Kategori { Id = 4, Ad = "Soğuk Algınlığı", CreatedDate = now, Status = DataStatus.Created }
            );

            // Markalar
            modelBuilder.Entity<Marka>().HasData(
                new Marka { Id = 1, Ad = "Pfizer", CreatedDate = now, Status = DataStatus.Created },
                new Marka { Id = 2, Ad = "Bayer", CreatedDate = now, Status = DataStatus.Created },
                new Marka { Id = 3, Ad = "Novartis", CreatedDate = now, Status = DataStatus.Created },
                new Marka { Id = 4, Ad = "Roche", CreatedDate = now, Status = DataStatus.Created },
                new Marka { Id = 5, Ad = "Eczacıbaşı", CreatedDate = now, Status = DataStatus.Created }
            );

            // Ürünler
            modelBuilder.Entity<Urun>().HasData(
                new Urun { Id = 1, Ad = "Augmentin 625mg", PiyasaFiyati = 45.50m, MarkaId = 1, KategoriId = 1, CreatedDate = now, Status = DataStatus.Created, UrunResim = "augmentin.jpg" },
                new Urun { Id = 2, Ad = "Aspirin 100mg", PiyasaFiyati = 12.75m, MarkaId = 2, KategoriId = 2, CreatedDate = now, Status = DataStatus.Created, UrunResim = "aspirin.jpg" },
                new Urun { Id = 3, Ad = "Supradyn Tablet", PiyasaFiyati = 67.20m, MarkaId = 2, KategoriId = 3, CreatedDate = now, Status = DataStatus.Created, UrunResim = "supradyn.jpg" },
                new Urun { Id = 4, Ad = "Parol 500mg", PiyasaFiyati = 8.90m, MarkaId = 5, KategoriId = 2, CreatedDate = now, Status = DataStatus.Created, UrunResim = "parol.jpg" },
                new Urun { Id = 5, Ad = "Tylol Hot", PiyasaFiyati = 23.40m, MarkaId = 3, KategoriId = 4, CreatedDate = now, Status = DataStatus.Created, UrunResim = "tylol.jpg" }
            );

            // Tedarikçiler
            modelBuilder.Entity<Tedarikci>().HasData(
                new Tedarikci { Id = 1, Ad = "Medikal Tedarik A.Ş.", Telefon = "0212-555-0101", Adres = "İstanbul Merkez", EPosta = "info@medikaltedarik.com", CreatedDate = now, Status = DataStatus.Created },
                new Tedarikci { Id = 2, Ad = "Pharma Dağıtım Ltd.", Telefon = "0312-555-0202", Adres = "Ankara Çankaya", EPosta = "satış@pharmadagitim.com", CreatedDate = now, Status = DataStatus.Created },
                new Tedarikci { Id = 3, Ad = "Sağlık Tedarik San. Tic.", Telefon = "0232-555-0303", Adres = "İzmir Konak", EPosta = "bilgi@sagliktedarik.com", CreatedDate = now, Status = DataStatus.Created }
            );

            // Eczaneler
            modelBuilder.Entity<Eczane>().HasData(
                new Eczane { Id = 1, EczaneAdi = "Şifa Eczanesi", SahipAdSoyad = "Ahmet Yılmaz", Adres = "Kadıköy Merkez", Telefon = "0216-555-1001", TicketAdet = 50, Bakiye = 1500.00m, IlceId = 1, CreatedDate = now, Status = DataStatus.Created },
                new Eczane { Id = 2, EczaneAdi = "Sağlık Eczanesi", SahipAdSoyad = "Fatma Kaya", Adres = "Beşiktaş Merkez", Telefon = "0212-555-1002", TicketAdet = 75, Bakiye = 2300.00m, IlceId = 2, CreatedDate = now, Status = DataStatus.Created },
                new Eczane { Id = 3, EczaneAdi = "Hayat Eczanesi", SahipAdSoyad = "Mehmet Demir", Adres = "Çankaya Merkez", Telefon = "0312-555-1003", TicketAdet = 30, Bakiye = 980.00m, IlceId = 4, CreatedDate = now, Status = DataStatus.Created },
                new Eczane { Id = 4, EczaneAdi = "Merkez Eczanesi", SahipAdSoyad = "Ayşe Öztürk", Adres = "Konak Merkez", Telefon = "0232-555-1004", TicketAdet = 60, Bakiye = 1750.00m, IlceId = 6, CreatedDate = now, Status = DataStatus.Created },
                new Eczane { Id = 5, EczaneAdi = "Yeni Eczane", SahipAdSoyad = "Ali Çelik", Adres = "Şişli Merkez", Telefon = "0212-555-1005", TicketAdet = 40, Bakiye = 1200.00m, IlceId = 3, CreatedDate = now, Status = DataStatus.Created }
            );

            // İhaleler - Static tarihler
            var startDate = new DateTime(2024, 6, 13, 9, 0, 0);
            var endDate = new DateTime(2024, 6, 28, 17, 0, 0);
            var finishDate = new DateTime(2024, 7, 3, 17, 0, 0);

            modelBuilder.Entity<Ihale>().HasData(
                new Ihale 
                { 
                    Id = 1, 
                    HedefMiktar = 1000, 
                    BaslangicTarihi = startDate, 
                    KapanisTarihi = endDate, 
                    BitisTarihi = finishDate, 
                    UrunIhaleFiyati = 40.00m, 
                    PiyasaFiyati = 45.50m, 
                    MinimumKatilim = 5, 
                    MaksimumMiktar = 200, 
                    UrunId = 1, 
                    TedarikciId = 1, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new Ihale 
                { 
                    Id = 2, 
                    HedefMiktar = 2000, 
                    BaslangicTarihi = startDate.AddDays(1), 
                    KapanisTarihi = endDate.AddDays(2), 
                    BitisTarihi = finishDate.AddDays(2), 
                    UrunIhaleFiyati = 10.50m, 
                    PiyasaFiyati = 12.75m, 
                    MinimumKatilim = 10, 
                    MaksimumMiktar = 300, 
                    UrunId = 2, 
                    TedarikciId = 2, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new Ihale 
                { 
                    Id = 3, 
                    HedefMiktar = 500, 
                    BaslangicTarihi = startDate.AddDays(2), 
                    KapanisTarihi = endDate.AddDays(3), 
                    BitisTarihi = finishDate.AddDays(3), 
                    UrunIhaleFiyati = 60.00m, 
                    PiyasaFiyati = 67.20m, 
                    MinimumKatilim = 3, 
                    MaksimumMiktar = 100, 
                    UrunId = 3, 
                    TedarikciId = 1, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new Ihale 
                { 
                    Id = 4, 
                    HedefMiktar = 1500, 
                    BaslangicTarihi = startDate.AddDays(-2), 
                    KapanisTarihi = endDate.AddDays(-1), 
                    BitisTarihi = finishDate.AddDays(-1), 
                    UrunIhaleFiyati = 7.50m, 
                    PiyasaFiyati = 8.90m, 
                    MinimumKatilim = 8, 
                    MaksimumMiktar = 250, 
                    UrunId = 4, 
                    TedarikciId = 3, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                }
            );

            // İhale İlçe İlişkileri
            modelBuilder.Entity<IhaleIlce>().HasData(
                new IhaleIlce { Id = 1, IhaleId = 1, IlceId = 1, CreatedDate = now, Status = DataStatus.Created }, // Augmentin - Kadıköy
                new IhaleIlce { Id = 2, IhaleId = 1, IlceId = 2, CreatedDate = now, Status = DataStatus.Created }, // Augmentin - Beşiktaş
                new IhaleIlce { Id = 3, IhaleId = 1, IlceId = 3, CreatedDate = now, Status = DataStatus.Created }, // Augmentin - Şişli
                new IhaleIlce { Id = 4, IhaleId = 2, IlceId = 4, CreatedDate = now, Status = DataStatus.Created }, // Aspirin - Çankaya
                new IhaleIlce { Id = 5, IhaleId = 2, IlceId = 5, CreatedDate = now, Status = DataStatus.Created }, // Aspirin - Keçiören
                new IhaleIlce { Id = 6, IhaleId = 3, IlceId = 6, CreatedDate = now, Status = DataStatus.Created }, // Supradyn - Konak
                new IhaleIlce { Id = 7, IhaleId = 3, IlceId = 7, CreatedDate = now, Status = DataStatus.Created }, // Supradyn - Karşıyaka
                new IhaleIlce { Id = 8, IhaleId = 4, IlceId = 1, CreatedDate = now, Status = DataStatus.Created }, // Parol - Kadıköy
                new IhaleIlce { Id = 9, IhaleId = 4, IlceId = 4, CreatedDate = now, Status = DataStatus.Created }  // Parol - Çankaya
            );

            // İhale Katılımları
            modelBuilder.Entity<IhaleKatilim>().HasData(
                new IhaleKatilim { Id = 1, TalepMiktar = 50, EczaneId = 1, IhaleId = 1, CreatedDate = now, Status = DataStatus.Created }, // Şifa Eczanesi - Augmentin
                new IhaleKatilim { Id = 2, TalepMiktar = 75, EczaneId = 2, IhaleId = 1, CreatedDate = now, Status = DataStatus.Created }, // Sağlık Eczanesi - Augmentin
                new IhaleKatilim { Id = 3, TalepMiktar = 40, EczaneId = 5, IhaleId = 1, CreatedDate = now, Status = DataStatus.Created }, // Yeni Eczane - Augmentin
                new IhaleKatilim { Id = 4, TalepMiktar = 100, EczaneId = 3, IhaleId = 2, CreatedDate = now, Status = DataStatus.Created }, // Hayat Eczanesi - Aspirin
                new IhaleKatilim { Id = 5, TalepMiktar = 30, EczaneId = 4, IhaleId = 3, CreatedDate = now, Status = DataStatus.Created }, // Merkez Eczanesi - Supradyn
                new IhaleKatilim { Id = 6, TalepMiktar = 80, EczaneId = 1, IhaleId = 4, CreatedDate = now, Status = DataStatus.Created }, // Şifa Eczanesi - Parol
                new IhaleKatilim { Id = 7, TalepMiktar = 60, EczaneId = 3, IhaleId = 4, CreatedDate = now, Status = DataStatus.Created }  // Hayat Eczanesi - Parol
            );

            // Sürücüler
            modelBuilder.Entity<Surucu>().HasData(
                new Surucu { Id = 1, AdSoyad = "Murat Kaya", Telefon = "0532-111-2233", CreatedDate = now, Status = DataStatus.Created },
                new Surucu { Id = 2, AdSoyad = "Hasan Demir", Telefon = "0533-222-3344", CreatedDate = now, Status = DataStatus.Created },
                new Surucu { Id = 3, AdSoyad = "Osman Çelik", Telefon = "0534-333-4455", CreatedDate = now, Status = DataStatus.Created },
                new Surucu { Id = 4, AdSoyad = "Kemal Yıldız", Telefon = "0535-444-5566", CreatedDate = now, Status = DataStatus.Created }
            );

            // Teslimatlar - Static tarihler
            var teslimatTarihi = new DateTime(2024, 6, 19, 14, 0, 0);
            modelBuilder.Entity<Teslimat>().HasData(
                // Şifa Eczanesi teslimatları
                new Teslimat 
                { 
                    Id = 1, 
                    TeslimEdildiMi = false, 
                    TeslimatTarihi = teslimatTarihi, 
                    OlusturulmaTarihi = now, 
                    Durum = TeslimatDurum.Yolda, 
                    IhaleKatilimId = 1, 
                    SurucuId = 1, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new Teslimat 
                { 
                    Id = 2, 
                    TeslimEdildiMi = true, 
                    TeslimatTarihi = teslimatTarihi.AddDays(-2), 
                    OlusturulmaTarihi = now.AddDays(-3), 
                    Durum = TeslimatDurum.TeslimEdildi, 
                    IhaleKatilimId = 6, 
                    SurucuId = 2, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                
                // Sağlık Eczanesi teslimatları
                new Teslimat 
                { 
                    Id = 3, 
                    TeslimEdildiMi = false, 
                    TeslimatTarihi = teslimatTarihi.AddDays(1), 
                    OlusturulmaTarihi = now, 
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    IhaleKatilimId = 2, 
                    SurucuId = 1, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                
                // Hayat Eczanesi teslimatları
                new Teslimat 
                { 
                    Id = 4, 
                    TeslimEdildiMi = false, 
                    TeslimatTarihi = teslimatTarihi.AddDays(2), 
                    OlusturulmaTarihi = now, 
                    Durum = TeslimatDurum.Yolda, 
                    IhaleKatilimId = 4, 
                    SurucuId = 3, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new Teslimat 
                { 
                    Id = 5, 
                    TeslimEdildiMi = false, 
                    TeslimatTarihi = teslimatTarihi.AddDays(3), 
                    OlusturulmaTarihi = now, 
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    IhaleKatilimId = 7, 
                    SurucuId = 4, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                
                // Merkez Eczanesi teslimatları
                new Teslimat 
                { 
                    Id = 6, 
                    TeslimEdildiMi = false, 
                    TeslimatTarihi = teslimatTarihi.AddDays(1), 
                    OlusturulmaTarihi = now, 
                    Durum = TeslimatDurum.Yolda, 
                    IhaleKatilimId = 5, 
                    SurucuId = 2, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                
                // Yeni Eczane teslimatları
                new Teslimat 
                { 
                    Id = 7, 
                    TeslimEdildiMi = true, 
                    TeslimatTarihi = teslimatTarihi.AddDays(-1), 
                    OlusturulmaTarihi = now.AddDays(-2), 
                    Durum = TeslimatDurum.TeslimEdildi, 
                    IhaleKatilimId = 3, 
                    SurucuId = 3, 
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                }
            );
            
            // Satış İlanları - Static tarihler
            modelBuilder.Entity<SatisIlan>().HasData(
                new SatisIlan 
                { 
                    Id = 1, 
                    BirimFiyat = 50.00m, 
                    Miktar = 20, 
                    SonKullanmaTarihi = new DateTime(2025, 6, 18), 
                    YayinAcilisTarihi = new DateTime(2024, 6, 13), 
                    Aciklama = "Yeni parti, son kullanma tarihi uzun. Toplu alımlarda indirim yapılabilir.", 
                    UrunId = 1, // Augmentin
                    EczaneId = 1, // Şifa Eczanesi
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new SatisIlan 
                { 
                    Id = 2, 
                    BirimFiyat = 15.75m, 
                    Miktar = 50, 
                    SonKullanmaTarihi = new DateTime(2025, 2, 18), 
                    YayinAcilisTarihi = new DateTime(2024, 6, 16), 
                    Aciklama = "Stok fazlası, uygun fiyat. Hızlı teslimat.", 
                    UrunId = 2, // Aspirin
                    EczaneId = 2, // Sağlık Eczanesi
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new SatisIlan 
                { 
                    Id = 3, 
                    BirimFiyat = 70.00m, 
                    Miktar = 15, 
                    SonKullanmaTarihi = new DateTime(2025, 4, 18), 
                    YayinAcilisTarihi = new DateTime(2024, 6, 17), 
                    Aciklama = "Premium vitamin kompleksi, yeni formül.", 
                    UrunId = 3, // Supradyn
                    EczaneId = 3, // Hayat Eczanesi
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new SatisIlan 
                { 
                    Id = 4, 
                    BirimFiyat = 9.50m, 
                    Miktar = 100, 
                    SonKullanmaTarihi = new DateTime(2025, 9, 18), 
                    YayinAcilisTarihi = new DateTime(2024, 6, 15), 
                    Aciklama = "Ağrı kesici, büyük stok miktarı mevcut.", 
                    UrunId = 4, // Parol
                    EczaneId = 1, // Şifa Eczanesi
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                },
                new SatisIlan 
                { 
                    Id = 5, 
                    BirimFiyat = 25.25m, 
                    Miktar = 30, 
                    SonKullanmaTarihi = new DateTime(2024, 12, 18), 
                    YayinAcilisTarihi = new DateTime(2024, 6, 18), 
                    Aciklama = "Soğuk algınlığı için etkili çözüm.", 
                    UrunId = 5, // Tylol Hot
                    EczaneId = 4, // Merkez Eczanesi
                    CreatedDate = now, 
                    Status = DataStatus.Created 
                }
            );
        }
    }
}