using System;

namespace PharmaCollectV1.BL.DTOs
{
    public class BildirimDTO
    {
        public int Id { get; set; }
        public int EczaneId { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime Tarih { get; set; }
        public bool OkunduMu { get; set; }
    }
}
