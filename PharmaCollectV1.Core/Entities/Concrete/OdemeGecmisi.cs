using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class OdemeGecmisi : BaseEntity
    {
        public DateTime Tarih { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeSekli { get; set; }
        public string Durum { get; set; }
        public string IslemKod { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
    }
} 