using Microsoft.Extensions.Logging;
using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class Eczane : BaseEntity
    {
        public string EczaneAdi { get; set; }
        public string SahipAdSoyad { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public int TicketAdet { get; set; }
        public decimal Bakiye { get; set; }
        public int IlceId { get; set; }
        
        // Premium Üyelik Alanları
        public string? UyelikTipi { get; set; } = "Standart"; // "Standart" veya "Premium"
        public DateTime? PremiumBaslangic { get; set; }
        public DateTime? PremiumBitis { get; set; }
        public bool PremiumAktifMi => UyelikTipi == "Premium" && 
                                      PremiumBaslangic.HasValue && 
                                      PremiumBitis.HasValue && 
                                      DateTime.Now >= PremiumBaslangic.Value && 
                                      DateTime.Now <= PremiumBitis.Value;
        
        // Navigation Properties
        public Ilce Ilce { get; set; }
        public ICollection<EczaneTalep> Talepler { get; set; }
        public ICollection<IhaleKatilim> IhaleKatilimlar { get; set; }
        public ICollection<SatisIlan> SatisIlanlari { get; set; }
        public ICollection<OdemeGecmisi> OdemeGecmisleri { get; set; }
        public ICollection<BakiyeIslem> BakiyeIslemleri { get; set; }
        public ICollection<PremiumUyelik> PremiumUyelikler { get; set; }
        public string? KullaniciId { get; set; }
        public bool OnaylandiMi { get; set; } = false;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
} 