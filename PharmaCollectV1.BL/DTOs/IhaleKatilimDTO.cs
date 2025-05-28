using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class IhaleKatilimDTO
    {
        public int Id { get; set; }
        public int TalepMiktar { get; set; }
        
        // Foreign Keys
        public int EczaneId { get; set; }
        public int IhaleId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
        public string UrunAdi { get; set; }
    }
} 