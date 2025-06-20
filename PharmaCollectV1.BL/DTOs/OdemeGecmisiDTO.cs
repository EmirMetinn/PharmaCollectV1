using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class OdemeGecmisiDTO
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public DateTime IslemTarihi { get; set; } // Controller compatibility
        public decimal Tutar { get; set; }
        public string OdemeSekli { get; set; } = "";
        public string Durum { get; set; } = "";
        public string IslemKod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public string IslemTuru { get; set; }

        // Foreign Key
        public int EczaneId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
    }
} 