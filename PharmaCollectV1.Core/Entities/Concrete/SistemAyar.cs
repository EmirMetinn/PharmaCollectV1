using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class SistemAyar : BaseEntity
    {
        public string Anahtar { get; set; }
        public string Deger { get; set; }
        public string Aciklama { get; set; }
    }
} 