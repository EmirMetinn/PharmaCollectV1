using PharmaCollectV1.Core.Entities.Abstract;
namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class BakiyeIslem : BaseEntity
    {
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }
        public int? OdemeGecmisiId { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
        public int IslemTuruId { get; set; }
        public IslemTuru IslemTuru { get; set; }
        public DateTime IslemTarihi { get; set; }
        public OdemeGecmisi OdemeGecmisi { get; set; }
    }
} 