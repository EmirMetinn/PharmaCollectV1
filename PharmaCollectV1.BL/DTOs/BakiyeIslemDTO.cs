using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class BakiyeIslemDTO
    {
        public int Id { get; set; }
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }
        public DateTime IslemTarihi { get; set; }
        
        // Foreign Keys
        public int? OdemeGecmisiId { get; set; }
        public int EczaneId { get; set; }
        public int IslemTuruId { get; set; }
        
        // Sadece düz metin navigation adları
        public string OdemeSekli { get; set; }
        public string EczaneAdi { get; set; }
        public string IslemTuruAdi { get; set; }
    }
} 