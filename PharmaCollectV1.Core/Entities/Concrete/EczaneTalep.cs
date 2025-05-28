using PharmaCollectV1.Core.Entities.Abstract;
namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class EczaneTalep : BaseEntity
    {
        public bool OnaylandiMi { get; set; }
        public int Miktar { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
        public int UrunId { get; set; }
        public Urun Urun { get; set; }
    }
} 