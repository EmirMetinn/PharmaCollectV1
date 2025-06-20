using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class EczaneTalepDTO
    {
        public int Id { get; set; }
        public bool OnaylandiMi { get; set; }
        public int Miktar { get; set; }
        public string Aciklama { get; set; } = "";
        public string Durum { get; set; } = "Beklemede";
        public DateTime TalepTarihi { get; set; }
        
        // Foreign Keys
        public int EczaneId { get; set; }
        public int UrunId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; } = "";
        public string UrunAdi { get; set; } = "";
    }
} 