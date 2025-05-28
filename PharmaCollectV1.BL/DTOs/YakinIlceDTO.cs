using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class YakinIlceDTO
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int IlceId { get; set; }
        public int YakinIlceId { get; set; }
        
        // Sadece düz metin navigation adları
        public string IlceAdi { get; set; }
        public string YakinIlceAdi { get; set; }
    }
} 