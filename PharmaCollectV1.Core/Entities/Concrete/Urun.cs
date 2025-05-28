using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Urun : BaseEntity
    {
        public string Ad { get; set; }
        public decimal PiyasaFiyati { get; set; }
        public string UrunResim { get; set; }
        public int MarkaId { get; set; }
        public Marka Marka { get; set; }
        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }
        public ICollection<EczaneTalep> EczaneTalepleri { get; set; }
        public ICollection<SatisIlan> SatisIlanlari { get; set; }
        public ICollection<Ihale> Ihaleler { get; set; }
    }
} 