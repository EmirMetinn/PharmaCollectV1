using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class Il : BaseEntity
    {
        public string Ad { get; set; }
        public ICollection<Ilce> Ilceler { get; set; }
    }
} 