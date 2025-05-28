using PharmaCollectV1.Core.Entities.Abstract;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    internal class SatisIlan : BaseEntity
    {
        public decimal BirimFiyat { get; set; }
        public int Miktar { get; set; }
        public DateTime SonKullanmaTarihi { get; set; }
        public DateTime YayinAcilisTarihi { get; set; }
        public int UrunId { get; set; }
        public Urun Urun { get; set; }
        public int EczaneId { get; set; }
        public Eczane Eczane { get; set; }
    }
} 