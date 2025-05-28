using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Surucu : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; }
        public ICollection<Teslimat> Teslimatlar { get; set; }
        public ICollection<SurucuBolgeAtama> BolgeAtamalari { get; set; }
    }
} 