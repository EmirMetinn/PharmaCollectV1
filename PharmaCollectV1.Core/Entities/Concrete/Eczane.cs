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
        
        // Koordinat bilgileri
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        
        public Ilce Ilce { get; set; }
        public ICollection<EczaneTalep> Talepler { get; set; }
        public ICollection<IhaleKatilim> IhaleKatilimlar { get; set; }
        public ICollection<SatisIlan> SatisIlanlari { get; set; }
        public ICollection<OdemeGecmisi> OdemeGecmisleri { get; set; }
        public ICollection<BakiyeIslem> BakiyeIslemleri { get; set; }
        public ICollection<PremiumUyelik> PremiumUyelikler { get; set; }
        public string? KullaniciId { get; set; }
        public bool OnaylandiMi { get; set; } = false;
    }
} 