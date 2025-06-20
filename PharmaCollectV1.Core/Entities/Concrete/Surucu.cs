using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class Surucu : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string? EPosta { get; set; }
        public string? PlakaNo { get; set; }
    
        public string? KullaniciId { get; set; } // Identity User ile bağlantı (mevcut sistem)
        public ICollection<Teslimat> Teslimatlar { get; set; }
        public ICollection<SurucuBolgeAtama> BolgeAtamalari { get; set; }
    }
} 