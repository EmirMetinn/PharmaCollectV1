using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class IhaleKatilim : BaseEntity
    {
        public int TalepMiktar { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
        public int IhaleId { get; set; }
        public Ihale Ihale { get; set; }
        public ICollection<Teslimat> Teslimatlar { get; set; }
    }
} 