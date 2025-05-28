using System;
using PharmaCollectV1.Core.Entities.Enums;

namespace PharmaCollectV1.BL.DTOs
{
    internal class TeslimatDTO
    {
        public int Id { get; set; }
        public bool TeslimEdildiMi { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        public TeslimatDurum Durum { get; set; }
        
        // Foreign Keys
        public int IhaleKatilimId { get; set; }
        public int SurucuId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EczaneAdi { get; set; }
        public string SurucuAdSoyad { get; set; }
    }
} 