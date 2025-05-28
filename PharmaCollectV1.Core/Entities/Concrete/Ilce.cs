using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Ilce : BaseEntity
    {
        public string Ad { get; set; }
        public int IlId { get; set; }
        public Il Il { get; set; }
        public ICollection<Eczane> Eczaneler { get; set; }
        public ICollection<YakinIlce> YakinIlceler { get; set; }
        public ICollection<IhaleIlce> IhaleIlceler { get; set; }
        public ICollection<SurucuBolgeAtama> SurucuBolgeAtamalari { get; set; }
    }
} 