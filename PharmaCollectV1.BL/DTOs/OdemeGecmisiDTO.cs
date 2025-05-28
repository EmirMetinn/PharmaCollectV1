using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class OdemeGecmisiDTO
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeSekli { get; set; }
        public string Durum { get; set; }
        public string IslemKod { get; set; }
        
        // Foreign Key
        public int EczaneId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
    }
} 