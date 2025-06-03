using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class YakinIlce : BaseEntity
    {
        public int IlceId { get; set; }
        public Ilce Ilce { get; set; }
        public int YakinIlceId { get; set; }
    }
}