using System;

namespace PharmaCollectV1.BL.DTOs
{
    internal class EczaneDTO
    {
        public int Id { get; set; }
        public string EczaneAdi { get; set; }
        public string SahipAdSoyad { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public int TicketAdet { get; set; }
        public decimal Bakiye { get; set; }
        
        // Foreign Keys
        public int IlceId { get; set; }
        public int KullaniciId { get; set; }
        
        // Sadece düz metin navigation adları
        public string IlceAdi { get; set; }
        public string IlAdi { get; set; }
        public string EPosta { get; set; }
    }
} 