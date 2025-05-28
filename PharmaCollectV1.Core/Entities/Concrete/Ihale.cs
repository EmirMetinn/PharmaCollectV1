using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Ihale : BaseEntity
    {
        public int HedefMiktar { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime KapanisTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public decimal UrunIhaleFiyati { get; set; }
        public decimal PiyasaFiyati { get; set; }
        public int MinimumKatilim { get; set; }
        public int MaksimumMiktar { get; set; }
        public int UrunId { get; set; }
        public Urun Urun { get; set; }
        public int TedarikciId { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public ICollection<IhaleKatilim> Katilimlar { get; set; }
        public ICollection<IhaleIlce> IhaleIlceler { get; set; }
    }
} 