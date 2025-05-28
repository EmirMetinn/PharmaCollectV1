using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Kategori : BaseEntity
    {
        public string Ad { get; set; }
        public ICollection<Urun> Urunler { get; set; }
    }
} 