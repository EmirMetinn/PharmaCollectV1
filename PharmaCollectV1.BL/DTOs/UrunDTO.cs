using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class UrunDTO
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public decimal PiyasaFiyati { get; set; }
        public string UrunResim { get; set; }
        
        // Foreign Keys
        public int MarkaId { get; set; }
        public int KategoriId { get; set; }
        
        // Sadece düz metin navigation adları
        public string MarkaAdi { get; set; }
        public string KategoriAdi { get; set; }
    }
} 