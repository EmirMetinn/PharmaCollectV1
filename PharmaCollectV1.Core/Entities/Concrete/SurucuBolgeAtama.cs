using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class SurucuBolgeAtama : BaseEntity
    {
        public int SurucuId { get; set; }
        public Surucu Surucu { get; set; }
        public int IlceId { get; set; }
        public Ilce Ilce { get; set; }
    }
} 