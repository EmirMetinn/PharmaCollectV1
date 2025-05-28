using PharmaCollectV1.Core.Entities.Abstract;
using System.Collections.Generic;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class Rol : BaseEntity
    {
        public string KullaniciRolu { get; set; }
        public ICollection<Kullanici> Kullanicilar { get; set; }
    }
} 