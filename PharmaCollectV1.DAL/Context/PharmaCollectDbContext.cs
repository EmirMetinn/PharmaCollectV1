using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace PharmaCollectV1.DAL.Context
{
    public class PharmaCollectDbContext : IdentityDbContext<IdentityUser,IdentityRole,string>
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
            
            // İlişki ve konfigürasyonlar
            modelBuilder.Entity<Teslimat>()
                .HasOne(t => t.Surucu)
                .WithMany(s => s.Teslimatlar)
                .HasForeignKey(t => t.SurucuId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Seed Data
            SeedData(modelBuilder);

            modelBuilder.Entity<Eczane>()
                .Property(e => e.OnaylandiMi)
                .HasDefaultValue(false);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Sabit tarih kullan
            var baseDate = new DateTime(2023, 1, 1);
            
            // Identity kullanıcıları Program.cs'de oluşturuluyor
            
            // İşlem Türleri
            modelBuilder.Entity<IslemTuru>().HasData(
                new IslemTuru { Id = 1, IslemAdi = "Bakiye Yükleme", CreatedDate = baseDate, Status = DataStatus.Created },
                new IslemTuru { Id = 2, IslemAdi = "İhale Katılım Ödemesi", CreatedDate = baseDate, Status = DataStatus.Created },
                new IslemTuru { Id = 3, IslemAdi = "Premium Üyelik Ödemesi", CreatedDate = baseDate, Status = DataStatus.Created },
                new IslemTuru { Id = 4, IslemAdi = "İade", CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // Sistem Ayarları
            modelBuilder.Entity<SistemAyar>().HasData(
                new SistemAyar { Id = 1, Anahtar = "SiteBaslik", Deger = "PharmaCollect", Aciklama = "Site başlığı", CreatedDate = baseDate, Status = DataStatus.Created },
                new SistemAyar { Id = 2, Anahtar = "IletisimTelefon", Deger = "0212 123 45 67", Aciklama = "İletişim telefon numarası", CreatedDate = baseDate, Status = DataStatus.Created },
                new SistemAyar { Id = 3, Anahtar = "IletisimEposta", Deger = "info@pharmacollect.com", Aciklama = "İletişim e-posta adresi", CreatedDate = baseDate, Status = DataStatus.Created },
                new SistemAyar { Id = 4, Anahtar = "PremiumUyelikUcret", Deger = "1000", Aciklama = "Premium üyelik ücreti", CreatedDate = baseDate, Status = DataStatus.Created },
                new SistemAyar { Id = 5, Anahtar = "GoogleMapsApiKey", Deger = "AIzaSyCGLIlkCFEl82GHXUYkKtCEJLK2eXiJWfI", Aciklama = "Google Maps API Anahtarı", CreatedDate = baseDate, Status = DataStatus.Created },
                new SistemAyar { Id = 6, Anahtar = "GeminiApiKey", Deger = "AIzaSyANpYe4ItOa9qweyvy5oLPHbjqKSxp54QY", Aciklama = "Gemini AI API Anahtarı", CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // İller
            modelBuilder.Entity<Il>().HasData(
                new Il { Id = 1, Ad = "İstanbul", CreatedDate = baseDate, Status = DataStatus.Created },
                new Il { Id = 2, Ad = "Ankara", CreatedDate = baseDate, Status = DataStatus.Created },
                new Il { Id = 3, Ad = "İzmir", CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // İlçeler
            modelBuilder.Entity<Ilce>().HasData(
                // İstanbul İlçeleri
                new Ilce { Id = 1, Ad = "Kadıköy", IlId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 2, Ad = "Beşiktaş", IlId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 3, Ad = "Şişli", IlId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 4, Ad = "Üsküdar", IlId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 5, Ad = "Beyoğlu", IlId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                
                // Ankara İlçeleri
                new Ilce { Id = 6, Ad = "Çankaya", IlId = 2, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 7, Ad = "Keçiören", IlId = 2, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 8, Ad = "Yenimahalle", IlId = 2, CreatedDate = baseDate, Status = DataStatus.Created },
                
                // İzmir İlçeleri
                new Ilce { Id = 9, Ad = "Konak", IlId = 3, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 10, Ad = "Karşıyaka", IlId = 3, CreatedDate = baseDate, Status = DataStatus.Created },
                new Ilce { Id = 11, Ad = "Bornova", IlId = 3, CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // Kategoriler
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Ağrı Kesiciler", CreatedDate = baseDate, Status = DataStatus.Created },
                new Kategori { Id = 2, Ad = "Antibiyotikler", CreatedDate = baseDate, Status = DataStatus.Created },
                new Kategori { Id = 3, Ad = "Vitaminler", CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // Markalar
            modelBuilder.Entity<Marka>().HasData(
                new Marka { Id = 1, Ad = "Novartis", CreatedDate = baseDate, Status = DataStatus.Created },
                new Marka { Id = 2, Ad = "Bayer", CreatedDate = baseDate, Status = DataStatus.Created },
                new Marka { Id = 3, Ad = "Pfizer", CreatedDate = baseDate, Status = DataStatus.Created },
                new Marka { Id = 4, Ad = "Roche", CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // Demo Sürücü
            modelBuilder.Entity<Surucu>().HasData(
                new Surucu { 
                    Id = 1, 
                    AdSoyad = "Demo Sürücü", 
                    Telefon = "05551234567",
                    EPosta = "demo@test.com",
                    PlakaNo = "34 ABC 123",
                    KullaniciId = null, // Program.cs'de bağlanacak
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Demo Eczaneler - Gerçek Türkiye Adresleri
            modelBuilder.Entity<Eczane>().HasData(
                // İstanbul Eczaneleri - Gerçek koordinatlarla
                new Eczane { 
                    Id = 1, 
                    EczaneAdi = "Sağlık Eczanesi", 
                    SahipAdSoyad = "Ahmet Yılmaz", 
                    Adres = "Bağdat Caddesi No:385, Selamiali Mahallesi, 34744 Kadıköy/İstanbul", 
                    Telefon = "02161234567", 
                    Bakiye = 5000, 
                    IlceId = 1, 
                    TicketAdet = 10,
                    Latitude = 40.9769m,
                    Longitude = 29.0375m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 2, 
                    EczaneAdi = "Hayat Eczanesi", 
                    SahipAdSoyad = "Mehmet Demir", 
                    Adres = "Barbaros Bulvarı No:145, Yıldız Mahallesi, 34349 Beşiktaş/İstanbul", 
                    Telefon = "02122345678", 
                    Bakiye = 7500, 
                    IlceId = 2, 
                    TicketAdet = 15,
                    Latitude = 41.0422m,
                    Longitude = 29.0084m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 3, 
                    EczaneAdi = "Merkez Eczanesi", 
                    SahipAdSoyad = "Ayşe Kaya", 
                    Adres = "Halaskargazi Caddesi No:278, Harbiye Mahallesi, 34367 Şişli/İstanbul", 
                    Telefon = "02123456789", 
                    Bakiye = 3000, 
                    IlceId = 3, 
                    TicketAdet = 5,
                    Latitude = 41.0370m,
                    Longitude = 28.9857m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 4, 
                    EczaneAdi = "Şifa Eczanesi", 
                    SahipAdSoyad = "Fatma Şahin", 
                    Adres = "Hakimiyeti Milliye Caddesi No:56, Doğancılar Mahallesi, 34664 Üsküdar/İstanbul", 
                    Telefon = "02164567890", 
                    Bakiye = 4500, 
                    IlceId = 4, 
                    TicketAdet = 8,
                    Latitude = 41.0214m,
                    Longitude = 29.0732m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 5, 
                    EczaneAdi = "İstiklal Eczanesi", 
                    SahipAdSoyad = "Ali Öztürk", 
                    Adres = "İstiklal Caddesi No:212, Asmalımescit Mahallesi, 34430 Beyoğlu/İstanbul", 
                    Telefon = "02125678901", 
                    Bakiye = 6000, 
                    IlceId = 5, 
                    TicketAdet = 12,
                    Latitude = 41.0369m,
                    Longitude = 28.9784m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                
                // Ankara Eczaneleri - Gerçek koordinatlarla
                new Eczane { 
                    Id = 6, 
                    EczaneAdi = "Başkent Eczanesi", 
                    SahipAdSoyad = "Zeynep Arslan", 
                    Adres = "Tunalı Hilmi Caddesi No:125, Kavaklıdere Mahallesi, 06700 Çankaya/Ankara", 
                    Telefon = "03124567890", 
                    Bakiye = 4200, 
                    IlceId = 6, 
                    TicketAdet = 8,
                    Latitude = 39.9208m,
                    Longitude = 32.8597m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 7, 
                    EczaneAdi = "Anadolu Eczanesi", 
                    SahipAdSoyad = "Hasan Kılıç", 
                    Adres = "Atatürk Bulvarı No:89, Keçiören Merkez Mahallesi, 06280 Keçiören/Ankara", 
                    Telefon = "03125678901", 
                    Bakiye = 3800, 
                    IlceId = 7, 
                    TicketAdet = 6,
                    Latitude = 39.9500m,
                    Longitude = 32.8543m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                
                // İzmir Eczaneleri - Gerçek koordinatlarla
                new Eczane { 
                    Id = 8, 
                    EczaneAdi = "Ege Eczanesi", 
                    SahipAdSoyad = "Elif Çelik", 
                    Adres = "Alsancak Caddesi No:67, Alsancak Mahallesi, 35220 Konak/İzmir", 
                    Telefon = "02323456789", 
                    Bakiye = 5500, 
                    IlceId = 9, 
                    TicketAdet = 11,
                    Latitude = 38.4192m,
                    Longitude = 27.1287m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Eczane { 
                    Id = 9, 
                    EczaneAdi = "Kordon Eczanesi", 
                    SahipAdSoyad = "Murat Özkan", 
                    Adres = "Bostanlı Caddesi No:234, Bostanlı Mahallesi, 35590 Karşıyaka/İzmir", 
                    Telefon = "02324567890", 
                    Bakiye = 4800, 
                    IlceId = 10, 
                    TicketAdet = 9,
                    Latitude = 38.4602m,
                    Longitude = 27.1567m,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Demo Tedarikçi
            modelBuilder.Entity<Tedarikci>().HasData(
                new Tedarikci { 
                    Id = 1, 
                    Ad = "MedPharma", 
                    Adres = "Organize Sanayi Bölgesi, 34555 İstanbul", 
                    Telefon = "02163334444", 
                    EPosta = "info@medpharma.com", 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Demo Ürünler
            modelBuilder.Entity<Urun>().HasData(
                new Urun { 
                    Id = 1, 
                    Ad = "Aspirin", 
                    PiyasaFiyati = 25.50M, 
                    UrunResim = "aspirin.jpg", 
                    MarkaId = 2, 
                    KategoriId = 1, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Urun { 
                    Id = 2, 
                    Ad = "Amoksisilin", 
                    PiyasaFiyati = 45.75M, 
                    UrunResim = "amoksisilin.jpg", 
                    MarkaId = 3, 
                    KategoriId = 2, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Urun { 
                    Id = 3, 
                    Ad = "Multivitamin", 
                    PiyasaFiyati = 60.00M, 
                    UrunResim = "multivitamin.jpg", 
                    MarkaId = 1, 
                    KategoriId = 3, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Demo İhaleler
            modelBuilder.Entity<Ihale>().HasData(
                new Ihale { 
                    Id = 1, 
                    UrunId = 1, 
                    TedarikciId = 1, 
                    HedefMiktar = 1000, 
                    UrunIhaleFiyati = 20.00M, 
                    PiyasaFiyati = 25.50M, 
                    BaslangicTarihi = new DateTime(2023, 1, 10), 
                    KapanisTarihi = new DateTime(2023, 1, 15),
                    BitisTarihi = new DateTime(2023, 1, 20), 
                    MinimumKatilim = 5,
                    MaksimumMiktar = 200,
                    Durum = IhaleDurum.Tamamlandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Ihale { 
                    Id = 2, 
                    UrunId = 2, 
                    TedarikciId = 1, 
                    HedefMiktar = 500, 
                    UrunIhaleFiyati = 40.00M, 
                    PiyasaFiyati = 45.75M, 
                    BaslangicTarihi = new DateTime(2023, 1, 15), 
                    KapanisTarihi = new DateTime(2023, 1, 22),
                    BitisTarihi = new DateTime(2023, 1, 25), 
                    MinimumKatilim = 3,
                    MaksimumMiktar = 150,
                    Durum = IhaleDurum.Aktif,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Ihale { 
                    Id = 3, 
                    UrunId = 3, 
                    TedarikciId = 1, 
                    HedefMiktar = 800, 
                    UrunIhaleFiyati = 55.00M, 
                    PiyasaFiyati = 60.00M, 
                    BaslangicTarihi = new DateTime(2023, 1, 12), 
                    KapanisTarihi = new DateTime(2023, 1, 17),
                    BitisTarihi = new DateTime(2023, 1, 19), 
                    MinimumKatilim = 4,
                    MaksimumMiktar = 180,
                    Durum = IhaleDurum.Tamamlandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // İhale İlçeleri
            modelBuilder.Entity<IhaleIlce>().HasData(
                // İhale 1 için ilçeler
                new IhaleIlce { Id = 1, IhaleId = 1, IlceId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new IhaleIlce { Id = 2, IhaleId = 1, IlceId = 2, CreatedDate = baseDate, Status = DataStatus.Created },
                new IhaleIlce { Id = 3, IhaleId = 1, IlceId = 3, CreatedDate = baseDate, Status = DataStatus.Created },
                
                // İhale 2 için ilçeler
                new IhaleIlce { Id = 4, IhaleId = 2, IlceId = 3, CreatedDate = baseDate, Status = DataStatus.Created },
                new IhaleIlce { Id = 5, IhaleId = 2, IlceId = 4, CreatedDate = baseDate, Status = DataStatus.Created },
                
                // İhale 3 için ilçeler
                new IhaleIlce { Id = 6, IhaleId = 3, IlceId = 1, CreatedDate = baseDate, Status = DataStatus.Created },
                new IhaleIlce { Id = 7, IhaleId = 3, IlceId = 5, CreatedDate = baseDate, Status = DataStatus.Created }
            );
            
            // İhale Katılımları
            modelBuilder.Entity<IhaleKatilim>().HasData(
                // İhale 1 için katılımlar
                new IhaleKatilim { 
                    Id = 1, 
                    IhaleId = 1, 
                    EczaneId = 1, 
                    TalepMiktar = 200,
                    Durum = IhaleKatilimDurum.Onaylandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new IhaleKatilim { 
                    Id = 2, 
                    IhaleId = 1, 
                    EczaneId = 2, 
                    TalepMiktar = 150,
                    Durum = IhaleKatilimDurum.Onaylandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                
                // İhale 3 için katılımlar
                new IhaleKatilim { 
                    Id = 3, 
                    IhaleId = 3, 
                    EczaneId = 1, 
                    TalepMiktar = 100,
                    Durum = IhaleKatilimDurum.Onaylandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new IhaleKatilim { 
                    Id = 4, 
                    IhaleId = 3, 
                    EczaneId = 5, 
                    TalepMiktar = 120,
                    Durum = IhaleKatilimDurum.Onaylandi,
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Teslimatlar
            modelBuilder.Entity<Teslimat>().HasData(
                // İhale 1'in teslimatları
                new Teslimat { 
                    Id = 1, 
                    IhaleKatilimId = 1, 
                    SurucuId = 1, 
                    TeslimatTarihi = new DateTime(2023, 1, 21), 
                    OlusturulmaTarihi = new DateTime(2023, 1, 18),
                    TeslimEdildiMi = false,
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Teslimat { 
                    Id = 2, 
                    IhaleKatilimId = 2, 
                    SurucuId = 1, 
                    TeslimatTarihi = new DateTime(2023, 1, 21), 
                    OlusturulmaTarihi = new DateTime(2023, 1, 18),
                    TeslimEdildiMi = false,
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                
                // İhale 3'ün teslimatları
                new Teslimat { 
                    Id = 3, 
                    IhaleKatilimId = 3, 
                    SurucuId = 1, 
                    TeslimatTarihi = new DateTime(2023, 1, 22), 
                    OlusturulmaTarihi = new DateTime(2023, 1, 19),
                    TeslimEdildiMi = false,
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new Teslimat { 
                    Id = 4, 
                    IhaleKatilimId = 4, 
                    SurucuId = 1, 
                    TeslimatTarihi = new DateTime(2023, 1, 22), 
                    OlusturulmaTarihi = new DateTime(2023, 1, 19),
                    TeslimEdildiMi = false,
                    Durum = TeslimatDurum.Hazirlaniyor, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Demo sürücü için bölge atamaları
            modelBuilder.Entity<SurucuBolgeAtama>().HasData(
                new SurucuBolgeAtama { 
                    Id = 1, 
                    SurucuId = 1, 
                    IlceId = 1, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new SurucuBolgeAtama { 
                    Id = 2, 
                    SurucuId = 1, 
                    IlceId = 2, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new SurucuBolgeAtama { 
                    Id = 3, 
                    SurucuId = 1, 
                    IlceId = 3, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new SurucuBolgeAtama { 
                    Id = 4, 
                    SurucuId = 1, 
                    IlceId = 4, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new SurucuBolgeAtama { 
                    Id = 5, 
                    SurucuId = 1, 
                    IlceId = 5, 
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
            
            // Admin Panel Modülleri için Test Verileri
            
            // Premium Üyelikler
            modelBuilder.Entity<PremiumUyelik>().HasData(
                new PremiumUyelik
                {
                    Id = 1,
                    EczaneId = 1,
                    BaslangicTarihi = baseDate.AddDays(-7),
                    BitisTarihi = baseDate.AddDays(23),
                    AktifMi = true,
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new PremiumUyelik
                {
                    Id = 2,
                    EczaneId = 2,
                    BaslangicTarihi = baseDate.AddDays(-45),
                    BitisTarihi = baseDate.AddDays(15),
                    AktifMi = true,
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new PremiumUyelik
                {
                    Id = 3,
                    EczaneId = 3,
                    BaslangicTarihi = baseDate.AddDays(-60),
                    BitisTarihi = baseDate.AddDays(-10),
                    AktifMi = false,
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                }
            );
            
            // Bakiye İşlemleri
            modelBuilder.Entity<BakiyeIslem>().HasData(
                new BakiyeIslem
                {
                    Id = 1,
                    EczaneId = 1,
                    Tutar = 1000,
                    Aciklama = "Bakiye yükleme",
                    IslemTuruId = 1,
                    IslemTarihi = baseDate,
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 2,
                    EczaneId = 2,
                    Tutar = 2500,
                    Aciklama = "Premium üyelik ödemesi",
                    IslemTuruId = 3,
                    IslemTarihi = baseDate.AddDays(-5),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 3,
                    EczaneId = 1,
                    Tutar = -500,
                    Aciklama = "İhale katılım ödemesi",
                    IslemTuruId = 2,
                    IslemTarihi = baseDate.AddDays(-2),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 4,
                    EczaneId = 3,
                    Tutar = 750,
                    Aciklama = "İade işlemi",
                    IslemTuruId = 4,
                    IslemTarihi = baseDate.AddDays(-7),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 5,
                    EczaneId = 1,
                    Tutar = 1500,
                    Aciklama = "Test bakiye yüklemesi",
                    IslemTuruId = 1,
                    IslemTarihi = baseDate.AddDays(-2),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 6,
                    EczaneId = 4,
                    Tutar = 3000,
                    Aciklama = "Premium üyelik aktivasyonu",
                    IslemTuruId = 3,
                    IslemTarihi = baseDate.AddDays(-1),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 7,
                    EczaneId = 5,
                    Tutar = -750,
                    Aciklama = "İhale katılım bedeli",
                    IslemTuruId = 2,
                    IslemTarihi = baseDate.AddDays(-3),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                },
                new BakiyeIslem
                {
                    Id = 8,
                    EczaneId = 2,
                    Tutar = 2000,
                    Aciklama = "Sistem bonusu",
                    IslemTuruId = 1,
                    IslemTarihi = baseDate.AddDays(-4),
                    CreatedDate = baseDate,
                    Status = DataStatus.Created
                }
            );
            
            // Yakın İlçeler
            modelBuilder.Entity<YakinIlce>().HasData(
                // İstanbul ilçeleri arası yakınlık
                new YakinIlce 
                { 
                    Id = 1, 
                    IlceId = 1, // Kadıköy
                    YakinIlceId = 4, // Üsküdar yakın
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new YakinIlce 
                { 
                    Id = 2, 
                    IlceId = 1, // Kadıköy
                    YakinIlceId = 5, // Beyoğlu yakın
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new YakinIlce 
                { 
                    Id = 3, 
                    IlceId = 2, // Beşiktaş
                    YakinIlceId = 3, // Şişli yakın
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new YakinIlce 
                { 
                    Id = 4, 
                    IlceId = 2, // Beşiktaş
                    YakinIlceId = 5, // Beyoğlu yakın
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                },
                new YakinIlce 
                { 
                    Id = 5, 
                    IlceId = 3, // Şişli
                    YakinIlceId = 5, // Beyoğlu yakın
                    CreatedDate = baseDate, 
                    Status = DataStatus.Created 
                }
            );
        }
    }
}