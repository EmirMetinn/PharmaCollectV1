using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class SistemLog : BaseEntity
    {
        public string Detay { get; set; }
        public string Tablo { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public int IslemTuruId { get; set; }
        public IslemTuru IslemTuru { get; set; }
        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; }
    }
} 