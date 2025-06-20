using System;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Areas.Surucu.Views.Models
{
    public class TeslimatViewModel
    {
        public int Id { get; set; }
        public string EczaneAdi { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public DateTime TeslimatTarihi { get; set; }
        public string Durum { get; set; }
        
        // Koordinat bilgileri için Eczane DTO'su
        public EczaneDTO Eczane { get; set; }
        
        // Direkt koordinat erişimi için
        public double? Latitude => Eczane?.Latitude;
        public double? Longitude => Eczane?.Longitude;
    }
} 