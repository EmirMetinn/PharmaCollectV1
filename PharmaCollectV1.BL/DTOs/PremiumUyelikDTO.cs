using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class PremiumUyelikDTO
    {
        public int Id { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool AktifMi { get; set; }
        
        // Foreign Key
        public int EczaneId { get; set; }
        
        // Navigation Property
        public string EczaneAdi { get; set; }
    }
} 