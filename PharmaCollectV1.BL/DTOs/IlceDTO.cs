using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class IlceDTO
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        
        // Foreign Key
        public int IlId { get; set; }
        
        // Sadece düz metin navigation adları
        public string IlAdi { get; set; }
        public int EczaneSayisi { get; set; }
    }
} 