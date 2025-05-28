using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class PremiumUyelik : BaseEntity
    {
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool AktifMi { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
    }
} 