using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class IhaleIlceDTO
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int IhaleId { get; set; }
        public int IlceId { get; set; }
        
        // Sadece düz metin navigation adları
        public string IlceAdi { get; set; }
    }
} 