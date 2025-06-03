using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class IPGirisTakibi : BaseEntity
    {
        public string IP { get; set; }
        public bool AktifMi { get; set; }
        public DateTime GirisZaman { get; set; }
        public DateTime CikisZaman { get; set; }
    }
} 