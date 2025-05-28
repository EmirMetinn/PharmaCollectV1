using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class KullaniciDTO
    {
        public int Id { get; set; }
        public string Sifre { get; set; }
        public string EPosta { get; set; }
        
        // Foreign Key
        public int RolId { get; set; }
        
        // Sadece düz metin navigation adları
        public string RolAdi { get; set; }
        public int EczaneSayisi { get; set; }
        public int SurucuSayisi { get; set; }
    }
} 