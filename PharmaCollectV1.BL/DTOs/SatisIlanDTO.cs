using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class SatisIlanDTO
    {
        public int Id { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Miktar { get; set; }
        public DateTime SonKullanmaTarihi { get; set; }
        public DateTime YayinAcilisTarihi { get; set; }
        public string Aciklama { get; set; }
        public bool AktifMi { get; set; }
        
        // Foreign Keys
        public int UrunId { get; set; }
        public int EczaneId { get; set; }
        
        // Sadece düz metin navigation adları
        public string UrunAdi { get; set; }
        public string EczaneAdi { get; set; }
        public string KategoriAdi { get; set; }
        public string MarkaAdi { get; set; }
    }
} 