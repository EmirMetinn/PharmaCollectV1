using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class SurucuDTO
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        
        // Foreign Key
        public string KullaniciId { get; set; }
        
        // Sadece düz metin navigation adları
        public string EPosta { get; set; }
    }
} 