using System;

namespace PharmaCollectV1.UI.Areas.Surucu.Views.Models
{
    internal class TeslimatViewModel
    {
        public int Id { get; set; }
        public string EczaneAdi { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public string Durum { get; set; }
    }
} 