using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class BakiyeIslemDTO
    {
        public int Id { get; set; }
        public decimal Tutar { get; set; }
        public decimal Miktar { get; set; } // Controller compatibility
        public string Aciklama { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string IslemTuru { get; set; } = "";
        
        // Foreign Keys
        public int? OdemeGecmisiId { get; set; }
        public int EczaneId { get; set; }
        public int IslemTuruId { get; set; }
        
        // Sadece düz metin navigation adları
        public string OdemeSekli { get; set; }
        public string EczaneAdi => Eczane?.EczaneAdi ?? "N/A";
        public string IslemTuruAdi => IslemTuru?.IslemAdi ?? "N/A";
        
        // Navigation Properties
        public EczaneDTO Eczane { get; set; }
        public IslemTuruDTO IslemTuru { get; set; }
    }
} 