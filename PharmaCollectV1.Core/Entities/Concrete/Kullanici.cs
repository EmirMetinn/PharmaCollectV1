using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Kullanici : BaseEntity
    {
        public string EPosta { get; set; }
        public string Sifre { get; set; }
        public int RolId { get; set; }
        public Rol Rol { get; set; }
        public ICollection<Eczane> Eczaneler { get; set; }
        public ICollection<Surucu> Suruculer { get; set; }
        public ICollection<IPGirisTakibi> IPGirisleri { get; set; }
    }
} 