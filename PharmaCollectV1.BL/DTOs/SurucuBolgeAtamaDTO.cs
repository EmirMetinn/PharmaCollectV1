using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class SurucuBolgeAtamaDTO
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int SurucuId { get; set; }
        public int IlceId { get; set; }
        
        
        // Sadece düz metin navigation adları
        public string SurucuAdSoyad { get; set; }
        public string IlceAdi { get; set; }
        public string IlAdi { get; set; }
    }
} 