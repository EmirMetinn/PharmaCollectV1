using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.DTOs
{
    internal class IPGirisTakibiDTO
    {
        public string IP { get; set; }
        public bool AktifMi { get; set; }
        public DateTime GirisZaman { get; set; }
        public DateTime CikisZaman { get; set; }
    }
}
