using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class IhaleKatilim : BaseEntity
    {
        public int TalepMiktar { get; set; }
        public IhaleKatilimDurum Durum { get; set; } = IhaleKatilimDurum.Beklemede;
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
        public int IhaleId { get; set; }
        public Ihale Ihale { get; set; }
        public ICollection<Teslimat> Teslimatlar { get; set; }
    }
} 