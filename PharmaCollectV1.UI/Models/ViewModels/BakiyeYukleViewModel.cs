using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class BakiyeYukleViewModel
    {
        [Required(ErrorMessage = "Bakiye miktarı zorunludur")]
        [Range(1, 50000, ErrorMessage = "Bakiye miktarı 1 ₺ ile 50.000 ₺ arasında olmalıdır")]
        [Display(Name = "Yüklenecek Miktar")]
        public decimal Miktar { get; set; }

        [Display(Name = "Mevcut Bakiye")]
        public decimal MevcutBakiye { get; set; }

        [Display(Name = "İşlem Sonrası Bakiye")]
        public decimal ToplamBakiye => MevcutBakiye + Miktar;

        [Display(Name = "Eczane Adı")]
        public string EczaneAdi { get; set; }

        public int EczaneId { get; set; }

        // Payment method selection (for future use)
        [Display(Name = "Ödeme Yöntemi")]
        public string OdemeYontemi { get; set; } = "KrediKarti";

        // Quick amount buttons
        public decimal[] HizliMiktarlar { get; set; } = { 100, 250, 500, 1000, 2500, 5000 };
    }
} 