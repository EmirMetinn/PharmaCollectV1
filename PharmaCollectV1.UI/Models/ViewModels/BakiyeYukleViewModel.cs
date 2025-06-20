using System.ComponentModel.DataAnnotations;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class BakiyeYukleViewModel
    {
        [Required(ErrorMessage = "Bakiye miktarı zorunludur")]
        [Range(1, 50000, ErrorMessage = "Bakiye miktarı 1 ₺ ile 50.000 ₺ arasında olmalıdır")]
        [Display(Name = "Yüklenecek Miktar")]
        public decimal Miktar { get; set; }

        [Required(ErrorMessage = "Yüklenecek miktar zorunludur")]
        [Range(1, 50000, ErrorMessage = "Yüklenecek miktar 1 ₺ ile 50.000 ₺ arasında olmalıdır")]
        [Display(Name = "Yüklenecek Miktar")]
        public decimal YuklenecekMiktar { get; set; }

        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = "";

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

        // Bakiye işlemleri listesi
        public List<BakiyeIslemDTO> BakiyeIslemleri { get; set; } = new List<BakiyeIslemDTO>();
    }
} 