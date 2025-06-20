using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class PremiumUyelikDTO
    {
        public int Id { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool AktifMi { get; set; }
        
        // Foreign Key
        public int EczaneId { get; set; }
        
        // Navigation Property
        public string EczaneAdi => Eczane?.EczaneAdi ?? "N/A";
        public EczaneDTO Eczane { get; set; }
    }
} 