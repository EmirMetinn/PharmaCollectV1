using PharmaCollectV1.BL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class PremiumOlViewModel
    {
        [Display(Name = "Premium Üyelik Fiyatı")]
        public decimal PremiumFiyati { get; set; } = 100.00m; // Sabit fiyat: Premium = 100₺

        [Display(Name = "Mevcut Bakiye")]
        public decimal MevcutBakiye { get; set; }

        [Display(Name = "İşlem Sonrası Bakiye")]
        public decimal IslemSonrasiBakiye => MevcutBakiye - PremiumFiyati;

        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; } = string.Empty;

        public int EczaneId { get; set; }

        [Display(Name = "Mevcut Üyelik Tipi")]
        public string MevcutUyelikTipi { get; set; } = "Standart";

        [Display(Name = "Premium Aktif Mi?")]
        public bool PremiumAktifMi { get; set; }

        [Display(Name = "Premium Başlangıç Tarihi")]
        public DateTime? PremiumBaslangic { get; set; }

        [Display(Name = "Premium Bitiş Tarihi")]
        public DateTime? PremiumBitis { get; set; }

        [Display(Name = "Premium Süre (Gün)")]
        public int PremiumSureGun { get; set; } = 365; // 1 yıl

        // Bakiye yeterli mi kontrol et
        public bool BakiyeYeterliMi => MevcutBakiye >= PremiumFiyati;

        // Premium avantajları (bilgilendirme için)
        public Dictionary<string, string> PremiumAvantajlari { get; set; } = new Dictionary<string, string>
        {
            { "Öncelikli İhale Erişimi", "Yeni ihalelere ilk erişim hakkı" },
            { "Gelişmiş Analiz Raporları", "Detaylı satış ve karlılık analizleri" },
            { "7/24 Premium Destek", "Öncelikli müşteri hizmetleri" },
            { "Özel İndirimler", "Premium üyeler için özel kampanyalar" },
            { "Sınırsız İhale Katılımı", "Ticket sınırı olmadan ihale katılımı" },
            { "API Erişimi", "Gelişmiş entegrasyon imkanları" },
            { "Toplu İşlem Desteği", "Bulk operasyonlar için özel araçlar" },
            { "Premium Rozet", "Profilde premium üye rozeti" }
        };

        // Premium paket seçenekleri
        public Dictionary<int, decimal> PremiumPaketleri { get; set; } = new Dictionary<int, decimal>
        {
            { 30, 30.00m },   // 1 ay - 30₺
            { 90, 80.00m },   // 3 ay - 80₺ (%11 indirim)
            { 180, 150.00m }, // 6 ay - 150₺ (%17 indirim)
            { 365, 250.00m }  // 1 yıl - 250₺ (%32 indirim)
        };

        [Display(Name = "Seçilen Paket Süresi (Gün)")]
        public int SecilenPaketSure { get; set; } = 365;

        // Seçilen pakete göre fiyat
        public decimal SecilenPaketFiyati => PremiumPaketleri.ContainsKey(SecilenPaketSure) 
            ? PremiumPaketleri[SecilenPaketSure] 
            : PremiumFiyati;

        // Seçilen pakete göre bitiş tarihi
        public DateTime YeniBitisTarihi => DateTime.Now.AddDays(SecilenPaketSure);

        public PremiumUyelikDTO? MevcutUyelik { get; set; }
        
        [Display(Name = "Paket Türü")]
        public string SecilenPaket { get; set; } = "Aylık";
        
        // Premium paket bilgileri
        public Dictionary<string, decimal> PaketFiyatlari { get; set; } = new Dictionary<string, decimal>
        {
            { "Aylık", 50m },
            { "3 Aylık", 120m },
            { "6 Aylık", 200m },
            { "Yıllık", 350m }
        };
        
        public List<string> PremiumOzellikler { get; set; } = new List<string>
        {
            "Sınırsız ihale katılımı",
            "Gelişmiş analitik raporlar",
            "Öncelikli müşteri desteği",
            "Özel indirimler ve kampanyalar",
            "Gelişmiş filtreleme seçenekleri",
            "Otomatik bildirimler"
        };
    }
} 