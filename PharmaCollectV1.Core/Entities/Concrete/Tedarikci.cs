using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Tedarikci : BaseEntity
    {
        public string Ad { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }
        public string EPosta { get; set; }
        public ICollection<Ihale> Ihaleler { get; set; }
    }
} 