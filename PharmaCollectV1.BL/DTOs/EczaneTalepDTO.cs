using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class EczaneTalepDTO
    {
        public int Id { get; set; }
        public bool OnaylandiMi { get; set; }
        public int Miktar { get; set; }
        
        // Foreign Keys
        public int EczaneId { get; set; }
        public int UrunId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
        public string UrunAdi { get; set; }
    }
} 