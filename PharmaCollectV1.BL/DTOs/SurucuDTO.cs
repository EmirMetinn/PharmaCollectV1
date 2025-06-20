using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class SurucuDTO
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string? EPosta { get; set; }
        public string? PlakaNo { get; set; }
        
        // Foreign Key
        public string? KullaniciId { get; set; }
    }
} 