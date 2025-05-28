using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Teslimat : BaseEntity
    {
        public bool TeslimEdildiMi { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        public TeslimatDurum Durum { get; set; }
        public int IhaleKatilimId { get; set; }
        public IhaleKatilim IhaleKatilim { get; set; }
        public int SurucuId { get; set; }
        public Surucu Surucu { get; set; }
    }
} 