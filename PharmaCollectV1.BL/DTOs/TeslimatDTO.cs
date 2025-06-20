using System;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.BL.DTOs
{
    public class TeslimatDTO
    {
        public int Id { get; set; }
        public bool TeslimEdildiMi { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        public TeslimatDurum Durum { get; set; }
        
        // Foreign Keys
        public int IhaleKatilimId { get; set; }
        public int SurucuId { get; set; }
        
        // Computed Properties
        public string EczaneAdi => Eczane?.EczaneAdi ?? "N/A";
        public string SurucuAdi => Surucu?.AdSoyad ?? "N/A";
        public string SurucuAdSoyad => Surucu?.AdSoyad ?? "N/A";
        
        // Sadece düz metin navigation adları
        public string EczaneAdres { get; set; }
        public string EczaneTelefon { get; set; }
        public int IhaleId { get; set; }
        public int SiraNo { get; set; }
        
        // Navigation Properties
        public EczaneDTO Eczane { get; set; }
        public SurucuDTO Surucu { get; set; }
        public int EczaneId { get; set; }
    }
} 