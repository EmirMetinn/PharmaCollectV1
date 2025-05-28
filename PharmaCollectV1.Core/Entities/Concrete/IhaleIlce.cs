using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class IhaleIlce : BaseEntity
    {
        public int IhaleId { get; set; }
        public Ihale Ihale { get; set; }
        public int IlceId { get; set; }
        public Ilce Ilce { get; set; }
    }
} 