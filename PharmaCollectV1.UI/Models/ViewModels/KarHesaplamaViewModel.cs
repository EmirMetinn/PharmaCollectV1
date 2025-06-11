using System;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class KarHesaplamaViewModel
    {
        [Required(ErrorMessage = "Ürün adı girilmelidir.")]
        [Display(Name = "Ürün Adı")]
        public string UrunAdi { get; set; }

        [Required(ErrorMessage = "Adet bilgisi girilmelidir.")]
        [Range(1, int.MaxValue, ErrorMessage = "Adet en az 1 olmalıdır.")]
        [Display(Name = "Adet")]
        public int Adet { get; set; }

        [Required(ErrorMessage = "İhale fiyatı girilmelidir.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "İhale fiyatı sıfırdan büyük olmalıdır.")]
        [Display(Name = "İhale Fiyatı (₺)")]
        public decimal IhaleFiyati { get; set; }

        [Required(ErrorMessage = "Piyasa fiyatı girilmelidir.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Piyasa fiyatı sıfırdan büyük olmalıdır.")]
        [Display(Name = "Piyasa Fiyatı (₺)")]
        public decimal PiyasaFiyati { get; set; }

        [Display(Name = "Toplam Kazanç (₺)")]
        public decimal? ToplamKar { get; set; } // View'da hesaplanıp gösterilecek
    }
}
